namespace InscriptionApp.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    internal sealed class Configuration : DbMigrationsConfiguration<InscriptionApp.Data.InscriptionDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            ContextKey = "InscriptionApp.Data.InscriptionDbContext";
        }

        protected override void Seed(InscriptionApp.Data.InscriptionDbContext context)
        {
            // Ajouter des données initiales si nécessaire
            base.Seed(context);
        }
    }
}
