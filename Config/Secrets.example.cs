namespace MultiHubApp.Config
{
    // Template for local secrets.
    // Copy this file to Config/Secrets.cs and put your own Firebase Web API key in it.
    // Config/Secrets.cs is ignored by git, so the real key never gets committed.
    // While Config/Secrets.cs is missing, this placeholder is compiled instead,
    // so the project still builds but sign-in will fail until a real key is set.
    public static class Secrets
    {
        public const string FirebaseApiKey = "YOUR_FIREBASE_WEB_API_KEY";
    }
}
