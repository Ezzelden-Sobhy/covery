using Data.Service;

namespace Application.Helper;

public static class  FirebaseAuth
{
    public static async Task<string> GetAccessTokenAsync(string rootPath)
    {
        //GoogleCredential credential;
        //using (var stream = new FileStream(rootPath +"/" + Config.FcmKeyFile, FileMode.Open, FileAccess.Read))
        //{
        //    credential = GoogleCredential.FromStream(stream)
        //        .CreateScoped("https://www.googleapis.com/auth/firebase.messaging");
        //}

        //var token = await credential.UnderlyingCredential.GetAccessTokenForRequestAsync();
        //return token;
        return "";
    }
}