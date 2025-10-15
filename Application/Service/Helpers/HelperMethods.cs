using Data.Service;
using Domain.Models;
using Jose;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Globalization;
using System.Reflection;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Application.ViewModels;
using SkiaSharp;
using QRCoder;
using Amazon.S3.Model;
using Amazon.S3;
using Application.ViewModels.Product;

namespace Application.Service.Helpers;

using System;
using System.Security.Cryptography;
using System.Text;

public static class WordPressPassword
{
    // The 64‑character set used by WordPress (phpass) to encode hash bytes.
    private const string Itoa64 = "./0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

    /// <summary>
    /// Verifies a plaintext password against a WordPress/Phpass hash.
    /// </summary>
    /// <param name="password">The plaintext password supplied by the user.</param>
    /// <param name="storedHash">The hash stored in the WordPress database (e.g. $P$B…).</param>
    /// <returns>True if the password matches the stored hash; otherwise false.</returns>
    public static bool VerifyPassword(string password, string storedHash)
    {
        // Basic validation of the hash format.
        if (string.IsNullOrEmpty(storedHash) || storedHash.Length != 34)
            return false;
        if (!storedHash.StartsWith("$P$") && !storedHash.StartsWith("$H$"))
            return false;

        // Determine the work factor (iteration count) from the 4th character.
        int countLog2 = Itoa64.IndexOf(storedHash[3]);
        // WordPress requires countLog2 to be between 7 and 30:contentReference[oaicite:3]{index=3}.
        if (countLog2 < 7 || countLog2 > 30)
            return false;
        int iterationCount = 1 << countLog2;

        // Extract the 8‑character salt:contentReference[oaicite:4]{index=4}.
        string salt = storedHash.Substring(4, 8);
        if (salt.Length != 8)
            return false;

        byte[] passwordBytes = Encoding.UTF8.GetBytes(password);

        // Compute initial MD5(salt + password) digest.
        byte[] hash;
        using (var md5 = MD5.Create())
        {
            hash = md5.ComputeHash(Encoding.UTF8.GetBytes(salt + password));

            // Perform key‑stretching: repeatedly hash MD5(prevHash + password) 'iterationCount' times:contentReference[oaicite:5]{index=5}.
            for (int i = 0; i < iterationCount; i++)
            {
                // Concatenate the previous hash bytes with the password bytes.
                byte[] combined = new byte[hash.Length + passwordBytes.Length];
                Buffer.BlockCopy(hash, 0, combined, 0, hash.Length);
                Buffer.BlockCopy(passwordBytes, 0, combined, hash.Length, passwordBytes.Length);
                hash = md5.ComputeHash(combined);
            }
        }

        // Encode the resulting 16‑byte digest into a 22‑character string using the custom 64‑character set.
        string encoded = Encode64(hash, 16);

        // Reconstruct the full hash and compare.
        string computedHash = storedHash.Substring(0, 12) + encoded;
        return string.Equals(computedHash, storedHash, StringComparison.Ordinal);
    }

    /// <summary>
    /// Encodes a sequence of bytes into a 64‑base string using WordPress’s encoding table.
    /// </summary>
    private static string Encode64(byte[] input, int length)
    {
        StringBuilder output = new StringBuilder();
        int i = 0;
        while (i < length)
        {
            int value = input[i++] & 0xff;
            output.Append(Itoa64[value & 0x3f]);
            if (i < length)
                value |= (input[i] & 0xff) << 8;
            output.Append(Itoa64[(value >> 6) & 0x3f]);
            if (i++ >= length) break;
            if (i < length)
                value |= (input[i] & 0xff) << 16;
            output.Append(Itoa64[(value >> 12) & 0x3f]);
            if (i++ >= length) break;
            output.Append(Itoa64[(value >> 18) & 0x3f]);
        }
        return output.ToString();
    }
}

public static class HelperMethods
{


    public static string? ToQrCode(this string ticketNumber, int? size = 5)
    {
        try
        {
            using (MemoryStream sm = new MemoryStream())
            {
                QRCodeGenerator qRCodeGenerator = new QRCodeGenerator();
                QRCodeData qRCodeData = qRCodeGenerator.CreateQrCode(ticketNumber, QRCodeGenerator.ECCLevel.Q);
                var qrCode = new SvgQRCode(qRCodeData);
                return qrCode.GetGraphic(size ?? 5);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }

        return null;
    }


    private static SKBitmap RenderSvgToBitmap(string svgText)
    {
        try
        {
            var svg = new SKSvg();
            using (var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(svgText)))
            {
                var picture = svg.Load(stream);
                if (picture != null)
                {
                    var bitmap = new SKBitmap((int)picture.CullRect.Width, (int)picture.CullRect.Height);
                    using (var canvas = new SKCanvas(bitmap))
                    {
                        canvas.DrawPicture(picture);
                    }

                    return bitmap;
                }
                else
                {
                    // Handle the case where picture is null
                    // Perhaps log an error or return a default bitmap
                    return null;
                }
            }
        }
        catch (Exception ex)
        {
            // Handle exceptions
            Console.WriteLine("An error occurred: " + ex.Message);
            return null;
        }
    }

    public static byte[] GenerateQRCodeImage(string text, string invoiceNumber)
    {
        using (var qrGenerator = new QRCodeGenerator())
        {
            var qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
            var svgQrCode = new SvgQRCode(qrCodeData);
            var svgText = svgQrCode.GetGraphic(20);

            // Convert SVG to Bitmap using SkiaSharp
            var svgBitmap = RenderSvgToBitmap(svgText);

            // Create final bitmap with text
            int width = svgBitmap.Width;
            int height = svgBitmap.Height + 40; // Adjust height to accommodate text

            using (var finalBitmap = new SKBitmap(width, height))
            using (var canvas = new SKCanvas(finalBitmap))
            {
                // Draw QR code
                canvas.Clear(SKColors.White);
                canvas.DrawBitmap(svgBitmap, 0, 0);

                // Draw text
                var paint = new SKPaint
                {
                    Color = SKColors.Black,
                    TextSize = 90,
                    IsAntialias = true,
                    TextAlign = SKTextAlign.Center
                };
                canvas.DrawText(invoiceNumber, width / 2, svgBitmap.Height + 30, paint);

                // Encode the image
                using (var image = SKImage.FromBitmap(finalBitmap))
                using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
                {
                    return data.ToArray();
                }
            }
        }
    }

    public static void AddModelStateError(ModelStateDictionary ModelState, IEnumerable<ErrorRequestViewModel> Errors)
    {
        foreach (var error in Errors)
            ModelState.AddModelError(error.Code, error.Description);
    }

    public static List<string> HiddenUsers()
    {
        return new List<string>()
        {
            "494b2239-5bd6-45e0-a2e4-b1b36ffb18ef", "74e5ca29-0135-4d98-8160-2a51394c8cec",
            "1b2d7150-805c-4863-885d-eb19093979e4", "fa4973c0-54a9-4322-9f01-b19ea83cd530"
        };
    }

    public static string FixNumber(string number)
    {
        if (number.StartsWith("00"))
        {
            number = number.ReplaceFirst("00", "+");
        }

        else if (number.StartsWith("05"))
        {
            number = number.ReplaceFirst("05", "+9665");
        }
        else if (number.StartsWith("5"))
        {
            number = number.ReplaceFirst("5", "+9665");
        }
        else if (number.StartsWith("+"))
        {
            number = number;
        }
        else
        {
            number = "+" + number;
        }

        return number;
    }

    public static string FixNumberForUnifonic(string number)
    {
        number = number.Replace(" ", "");
        number = number.Replace("(", "");
        number = number.Replace(")", "");
        number = number.Replace("?", "0");
        number = number.Replace("?", "1");
        number = number.Replace("?", "2");
        number = number.Replace("?", "3");
        number = number.Replace("?", "4");
        number = number.Replace("?", "5");
        number = number.Replace("?", "6");
        number = number.Replace("?", "7");
        number = number.Replace("?", "8");
        number = number.Replace("?", "9");
        number = number.Replace("+", "");


        if (number.StartsWith("00"))
        {
            number = number.ReplaceFirst("00", "");
        }
        else if (number.StartsWith("05"))
        {
            number = number.ReplaceFirst("05", "9665");
        }
        else if (number.StartsWith("5") && number.Length <= 9)
        {
            number = number.ReplaceFirst("5", "9665");
        }

        return number;
    }

    public static string ReplaceFirst(this string text, string search, string replace)
    {
        int pos = text.IndexOf(search);
        if (pos < 0)
        {
            return text;
        }

        return text.Substring(0, pos) + replace + text.Substring(pos + search.Length);
    }

    public static string GenerateSignature(string passPhrase, Dictionary<string, string> data)
    {
        data.Remove("signature");
        var dataString = data.OrderBy(x => x.Key)
            .Select(x => $"{x.Key}={x.Value}")
            .Aggregate((x, y) => $"{x}{y}");

        var dataBytes = Encoding.UTF8.GetBytes($"{passPhrase}{dataString}{passPhrase}");
        var signature = SHA256.Create().ComputeHash(dataBytes);
        return BitConverter.ToString(signature).Replace("-", string.Empty).ToLower();
    }


    public static bool ValidateSignature(string signature, string passPhrase, Dictionary<string, string> data)
    {
        var generatedSignature = GenerateSignature(passPhrase, data);
        return signature == generatedSignature;
    }


    public static String GetHash(String text, String key)
    {
        // change according to your needs, an UTF8Encoding
        // could be more suitable in certain situations
        ASCIIEncoding encoding = new ASCIIEncoding();

        Byte[] textBytes = encoding.GetBytes(text);
        Byte[] keyBytes = encoding.GetBytes(key);

        Byte[] hashBytes;

        using (HMACSHA256 hash = new HMACSHA256(keyBytes))
            hashBytes = hash.ComputeHash(textBytes);

        return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
    }

    private static string FixBase64String(string str)
    {
        while (str.Length % 4 != 0)
        {
            str = str.PadRight(str.Length + 1, '=');
        }

        return str.Replace("-", "+").Replace("_", "/");
    }

    public static double CalucRating(int rateSum, int rateCount)
    {
        if (rateSum > 0 && rateCount > 0)
        {
            var ratingPercent = ((rateSum * 100) / rateCount) / 5;
            return (((double)ratingPercent / 100) * 5);
        }

        return 0;
    }

    public static Dictionary<string, TValue> ToDictionary<TValue>(object obj)
    {
        var json = JsonConvert.SerializeObject(obj);
        var dictionary = JsonConvert.DeserializeObject<Dictionary<string, TValue>>(json);
        return dictionary;
    }

    public static string SelectByLanguage(string language, string en, string ar, string fr)
    {
        if (language == "ar")
        {
            return ar;
        }
        else if (language == "en")
        {
            return en;
        }
        else if (language == "fr")
        {
            return fr;
        }
        else
        {
            return en;
        }
    }

    public static T GetJson<T>(string obj)
    {
        var dictionary = JsonConvert.DeserializeObject<T>(obj);
        return dictionary;
    }

    public static List<DateTime> GetWeekdayInRange(DateTime today, DateTime from, DateTime to,
        DayOfWeek day, int durationBeforeOrder, DateTime timeFrom, bool allDay)
    {
        const int daysInWeek = 7;
        var result = new List<DateTime>();
        TimeSpan time = timeFrom.TimeOfDay;
        DateTime dateTodayWithTime = today.Date.Add(time);
        var daysToAdd = ((int)day - (int)from.DayOfWeek + daysInWeek) % daysInWeek;

        do
        {
            from = from.AddDays(daysToAdd);
            if (from.Date <= to.Date)
            {
                if (from.Date == today.Date && (allDay || today <= dateTodayWithTime.AddHours(-durationBeforeOrder)))
                {
                    result.Add(today);
                }
                else if (from.Date != today.Date && from.Date >= today.Date &&
                         (allDay || today <= from.Date.Add(time).AddHours(-durationBeforeOrder)))
                {
                    result.Add(from);
                }

                daysToAdd = daysInWeek;
            }
        } while (from.Date < to.Date);

        return result;
    }

    public static string RNGCharacterMask(string? existKey = null)
    {
        if (!string.IsNullOrEmpty(existKey))
        {
            return existKey;
        }

        int maxSize = 15;
        char[] chars = new char[62];
        string a;
        a = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
        chars = a.ToCharArray();
        int size = maxSize;
        byte[] data = new byte[1];
        RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider();
        crypto.GetNonZeroBytes(data);
        size = maxSize;
        data = new byte[size];
        crypto.GetNonZeroBytes(data);
        StringBuilder result = new StringBuilder(size);
        foreach (byte b in data)
        {
            result.Append(chars[b % (chars.Length - 1)]);
        }

        return result.ToString();
    }

    public static string GenerateKey(int maxSize = 10)
    {
        char[] chars = new char[62];
        string a;
        a = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
        chars = a.ToCharArray();
        int size = maxSize;
        byte[] data = new byte[1];
        RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider();
        crypto.GetNonZeroBytes(data);
        size = maxSize;
        data = new byte[size];
        crypto.GetNonZeroBytes(data);
        StringBuilder result = new StringBuilder(size);
        foreach (byte b in data)
        {
            result.Append(chars[b % (chars.Length - 1)]);
        }

        return result.ToString();
    }

    public static Func<List<int>, bool> MatchRate(int? rate = 0)
    {
        return e => (Math.Round(CalucRating(e.Sum(), e.Count)) == rate);
    }

    public static decimal CalculatePriceWithTax(this decimal price, int tax)
    {
        double taxRate = (double)tax / 100;
        var res = decimal.Round(price + (price * (decimal)taxRate), 2, MidpointRounding.AwayFromZero);
        return res;
    }

    public static decimal CalculateTaxFromPriceWithTax(this decimal priceWithTax, int tax)
    {
        decimal taxRate = (decimal)tax / 100;
        var res = decimal.Round(priceWithTax - (priceWithTax / (1 + taxRate)), 2, MidpointRounding.AwayFromZero);
        return res;
    }

    public static decimal CalculatePriceWithDiscountPercent(this decimal price, decimal discount)
    {
        var res = discount / 100;
        return res <= 0 ? 0 : decimal.Round(price - (price * res), 2, MidpointRounding.AwayFromZero);
    }

    public static decimal CalculatePriceWithDiscount(this decimal price, decimal discount)
    {
        var res = price - discount;
        return res <= 0 ? 0 : decimal.Round(price - discount, 2, MidpointRounding.AwayFromZero);
    }

    public static CultureInfo GetCultureInfo(string code)
    {
        return new CultureInfo(code);
    }

    public static string GenerateRandomPassword(int length, bool numbersOnly = false)
    {
        string allowedChars = "";
        if (numbersOnly)
        {
            allowedChars = "0123456789";
        }
        else
        {
            allowedChars = "abcdefghigklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        }

        char[] chars = new char[length];
        Random rd = new Random();
        for (int i = 0; i < length; i++)
        {
            chars[i] = allowedChars[rd.Next(0, allowedChars.Length)];
        }

        return new string(chars);
    }


    public static string ConvertStringToEnum<T>(string status)
    {
        Enum name = (Enum)Enum.Parse(typeof(T), status);
        return name.DisplayName();
    }

    public static string ConvertHtmlToPlainTxt(string text)
    {
        return Regex.Replace(text, @"<(.|\n)*?>", "");
    }

    public static double? GetDiscount(this double? price, double? discount)
    {
        if (discount != null && discount > 0)
        {
            double? discounted_price = (price - (price * discount / 100));
            return discounted_price;
        }

        return price;
    }

    public static decimal VatPrice(decimal price, int vat)
    {
        return (price / 100) * vat;
    }

    public static double CalculateIncloudVat(double price, double vat)
    {
        double CR = (vat + 100) / 100;
        return price * CR;
    }

    public static decimal VatCost(decimal incVAT, int vat)
    {
        decimal cPrice = (decimal)(vat + 100) / 100;
        decimal tCost = incVAT * cPrice;
        return tCost - incVAT;
    }

    public static decimal GetPrice(decimal vat, decimal priceIncludeVat)
    {
        return priceIncludeVat - vat;
    }

    public static double? GetAmount(this double? price, double? discount)
    {
        if (discount != null && discount > 0)
        {
            double? discounted_price = (price * discount / 100);
            return discounted_price;
        }

        return price;
    }

    public static HtmlString StringEnumDisplayNameFor(this Enum item)
    {
        var type = item.GetType();
        var member = type.GetMember(item.ToString());
        CustomAttributeData displayName = (CustomAttributeData)member[0].CustomAttributes.FirstOrDefault();

        if (displayName != null)
        {
            return new HtmlString(displayName.ConstructorArguments.FirstOrDefault().Value.ToString());
        }

        return new HtmlString(item.ToString());
    }

    public static string GenerateHashKey(string eventId)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(eventId));
            StringBuilder sb = new StringBuilder();

            foreach (byte b in hashBytes)
            {
                sb.Append(b.ToString("x2")); // Convert each byte to its hexadecimal representation
            }

            return sb.ToString();
        }
    }

    public static string GenerateAppleJwtToken(IConfiguration _configuration)
    {
        var header = new Dictionary<string, object>()
        {
            { "alg", "ES256" },
            { "kid", "QB4U6Z3WYN" },
            { "typ", "JWT" }
        };

        var payload = new Dictionary<string, object>
        {
            { "iss", "69a6de90-d1f9-47e3-e053-5b8c7c11a4d1" },
            { "iat", DateTimeOffset.UtcNow.ToUnixTimeSeconds() },
            { "exp", DateTimeOffset.UtcNow.AddMinutes(15).ToUnixTimeSeconds() },
            { "aud", "appstoreconnect-v1" },
            { "bid", "sa.sela.datamx" }
        };
        var privateKey = _configuration["Authentication:Apple:TokenKey"];

        using (ECDsa key = ECDsa.Create())
        {
            key.ImportPkcs8PrivateKey(Convert.FromBase64String(privateKey), out _);
            string token = JWT.Encode(payload, key, JwsAlgorithm.ES256, header);
            return token;
        }

        return null;
    }

    public static string GetClientToken()
    {
        return Guid.NewGuid().ToString() + Guid.NewGuid().ToString();
    }

    public static string GetClientId()
    {
        return Guid.NewGuid().ToString().Replace("-", "");
    }


    public static List<SelectListItem> ToSelectList<TEnum>(this TEnum obj)
        where TEnum : struct, IComparable, IFormattable, IConvertible
    {
        return new SelectList(Enum.GetValues(typeof(TEnum))
            .OfType<Enum>()
            .Select(x => new SelectListItem
            {
                Text = Enum.GetName(typeof(TEnum), x),
                Value = (Convert.ToInt32(x))
                    .ToString()
            }), "Value", "Text").ToList();
    }


    public static MemoryCacheEntryOptions GetCacheEntryOptionMinute(int value)
    {
        return new MemoryCacheEntryOptions
        {
            // AbsoluteExpiration = DateTime.Now.AddMinutes(AbsoluteExpirationMinute),
            // SlidingExpiration = TimeSpan.FromMinutes(SlidingExpirationMinute),
            //
            AbsoluteExpiration = DateTime.Now.AddMinutes(value),
            SlidingExpiration = TimeSpan.FromMinutes(value),
            Size = 1024,
        };
    }

    public static Dictionary<int, double> CalculateStarPercentages(List<ReviewVM> reviews)
    {
        if (reviews == null || !reviews.Any())
            return new Dictionary<int, double> { { 1, 0 }, { 2, 0 }, { 3, 0 }, { 4, 0 }, { 5, 0 } };

        var totalReviews = reviews.Count;

        return reviews
            .GroupBy(r => r.Rating)
            .ToDictionary(
                g => g.Key,
                g => Math.Round((double)g.Count() / totalReviews * 100, 2)
            );
    }


    public static MemoryCacheEntryOptions GetCacheEntryOptionDays(int value)
    {
        return new MemoryCacheEntryOptions
        {
            // AbsoluteExpiration = DateTime.Now.AddMinutes(AbsoluteExpirationMinute),
            // SlidingExpiration = TimeSpan.FromMinutes(SlidingExpirationMinute),
            //
            AbsoluteExpiration = DateTime.Now.AddSeconds(value),
            SlidingExpiration = TimeSpan.FromSeconds(value),
            Size = 1024,
        };
    }


    public static string GetLanguage(HttpRequest request)
    {
        var language = string.IsNullOrEmpty(request.Headers["language"])
            ? "en"
            : request.Headers["language"].ToString();
        return language;
    }


    public static string? GetIpAddress(IHttpContextAccessor _httpContextAccessor)
    {
        var ipAddress = string.IsNullOrEmpty(_httpContextAccessor.HttpContext.Request.Headers["X-Forwarded-For"])
            ? "0:0:0:1"
            : _httpContextAccessor.HttpContext.Request.Headers["X-Forwarded-For"].ToString();
        return ipAddress;
    }

    public static string? GetUserId(IHttpContextAccessor _httpContextAccessor,
        UserManager<ApplicationUser> _userManager)
    {
        var updatedByUserId = _httpContextAccessor?.HttpContext?.User != null
            ? _userManager.GetUserId(_httpContextAccessor?.HttpContext?.User) ??
              Config.AdminUserId
            : Config.AdminUserId;
        return updatedByUserId;
    }


    public static string? GetUserId(ClaimsPrincipal user)
    {
        // Retrieve the user's unique identifier (user ID)
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier);

        // Check if the claim exists
        if (userIdClaim != null)
        {
            return userIdClaim.Value;
        }
        else
        {
            // Handle the case where the user ID claim is not found
            return null;
        }
    }

    public static async Task<bool> PutObject(IFormFile file, string fileName, string bucket)
    {
        try
        {
            // connecting to the client
            var client = new AmazonS3Client(Config.RegionEndpoint);
            if (Config.Env == SysEnvironment.Development || Config.Env == SysEnvironment.Local)
            {
                client = new AmazonS3Client(Config.AWSAccessKey, Config.AWSSecretKey, Config.RegionEndpoint);
            }

            // get the file and convert it to the byte[]
            byte[] fileBytes = new byte[file.Length];
            file.OpenReadStream().Read(fileBytes, 0, int.Parse(file.Length.ToString()));

            // create unique file name for prevent the mess
            //  var fileName = Guid.NewGuid() + file.FileName;

            PutObjectResponse response = null;
            using (var stream = new MemoryStream(fileBytes))
            {
                var request = new PutObjectRequest
                {
                    BucketName = bucket,
                    Key = fileName,
                    InputStream = stream,
                    ContentType = file.ContentType,
                    //CannedACL = S3CannedACL.PublicRead,
                };

                response = await client.PutObjectAsync(request);
            }

            ;

            if (response.HttpStatusCode == System.Net.HttpStatusCode.OK)
            {
                // this model is up to you, in my case I have to use it following;
                return true;
            }
        }
        catch (Exception ex)
        {
            return false;
        }

        return false;
    }

    public static async Task<bool> PutObjectWithBytes(byte[] file, string contentType, string fileName, string bucket)
    {
        try
        {
            // connecting to the client
            var client = new AmazonS3Client(Config.RegionEndpoint);
            if (Config.Env == SysEnvironment.Development || Config.Env == SysEnvironment.Local)
            {
                client = new AmazonS3Client(Config.AWSAccessKey, Config.AWSSecretKey, Config.RegionEndpoint);
            }

            PutObjectResponse response = null;
            using (var stream = new MemoryStream(file))
            {
                var request = new PutObjectRequest
                {
                    BucketName = bucket,
                    Key = fileName,
                    InputStream = stream,
                    ContentType = contentType,
                    //CannedACL = S3CannedACL.PublicRead,
                };

                response = await client.PutObjectAsync(request);
            }

            ;

            if (response.HttpStatusCode == System.Net.HttpStatusCode.OK)
            {
                // this model is up to you, in my case I have to use it following;
                return true;
            }
        }
        catch (Exception ex)
        {
            return false;
        }

        return false;
    }

    public static async Task<string> PutAPIObject(IFormFile file)
    {
        if (file != null)
        {
            var fileName = Guid.NewGuid().ToString().Replace("-", "") + Path.GetExtension(file.FileName);
            var result = await PutObject(file, Config.AWSImagePath + fileName, Config.AWSBucketAssets);
            if (result)
            {
                var _link = Config.AWSImagePath + fileName;
                return _link;
            }
        }

        return string.Empty;
    }
}