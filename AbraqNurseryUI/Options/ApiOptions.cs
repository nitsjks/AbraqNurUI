namespace AbraqNurseryUI.Options
{
    public class ApiOptions
    {
        public string BaseUrl { get; set; } = string.Empty;
        public ApiEndpoints Endpoints { get; set; } = new();
        public ApiDefaults Defaults { get; set; } = new();
    }

    public class ApiEndpoints
    {
       // public string HospitalDetails { get; set; } = "ht";
        public string Login { get; set; } = "Login";
        //public string SpeciesCategories { get; set; } = "ac";
        //public string SpeciesDetails { get; set; } = "ac/0_0";
        //public string CreateSpecies { get; set; } = "ac/1";
        //public string CreateBreeds { get; set; } = "ac/1";

        //public string SpeciesByCategory { get; set; } = "ac/1_{0}";     
        //public string BreedsByCategory { get; set; } = "ac/2_{0}";
    }

    public class ApiDefaults
    {
        public string LoginToken { get; set; } = string.Empty;
        public string SecretKey { get; set; } = string.Empty;
    }
}
