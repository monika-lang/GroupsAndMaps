namespace EFP48.Data.Profiles.ProductProfiles
{
    public class ProductCardDetailedProfile
    {
        public string CategoryName { get; set; } = string.Empty;
        public string BrandName {  get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public double Price { get; set; }

        public override string ToString()
        {
            return $@"
_____________________
    image.png
_____________________
      {Name}
      {Price}
      {CategoryName}
      {BrandName}
_____________________
";
        }
    }
}
