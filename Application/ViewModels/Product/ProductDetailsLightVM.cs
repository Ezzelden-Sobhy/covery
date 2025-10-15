using Domain.Models.Category;
using Domain.Models.Product;
using Domain.Models.Sections;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.ViewModels.HomePage;
using Application.ViewModels.Category;
using Domain.Models.ProductAttributes;
using Application.ViewModels.Attributes;
using Domain.Models.AttributeCombination;

namespace Application.ViewModels.Product
{
    public class ProductDetailsLightVM 
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? ShortDescription { get; set; }
        public string? FullDescription { get; set; }
        public double? Rate { get; set; }
        public string? Picture { get; set; }
        public decimal? ProductPrice { get; set; }

        public ICollection<SectionProductLightVM>? ProductCategories { get; set; }
        public ICollection<SectionProductLightVM>? RelatedProduct { get; set; }
        public string? BrandName { get; set; }
        public int? ReviewsCount { get; set; }
        public List<string>? CategoryName { get; set; }
        public List<int>? catIds { get; set; }  //categoryIds
        public bool DisableBuyButton { get; set; }
        public bool AllowCustomerReviews { get; set; }

        public ProductRating? ProductRating { get; set; }

        // Add meta data properties
        public string? MetaTitle { get; set; }
        public string? MetaDescription { get; set; }
        public string? MetaKeywords { get; set; }
        public ICollection<ProductAttributeMappingDto>? ProductAttributeMappings { get; set; }


        public ICollection<ProductGallery>? ProductGalleries { get; set; }
        public ICollection<ProductTipLightVM>? ProductTips { get; set; }
        public ICollection<ProductReviewLightVM>? ProductReviews { get; set; }
        public ICollection<ProductReviewTipLightVM>? ProductReviewTips { get; set; }




    }



}
