namespace InscriptionApp.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AnnéeScolaires",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 50),
                        Libelle = c.String(nullable: false, maxLength: 200),
                    })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.Inscriptions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Date = c.DateTime(nullable: false),
                        Montant = c.Decimal(nullable: false, precision: 10, scale: 2),
                        Statut = c.Int(nullable: false),
                        EtudiantId = c.Int(nullable: false),
                        ClasseId = c.Int(nullable: false),
                        AnnéeScolaireId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AnnéeScolaires", t => t.AnnéeScolaireId, cascadeDelete: true)
                .ForeignKey("dbo.Classes", t => t.ClasseId, cascadeDelete: true)
                .ForeignKey("dbo.Etudiants", t => t.EtudiantId, cascadeDelete: true)
                .Index(t => t.EtudiantId)
                .Index(t => t.ClasseId)
                .Index(t => t.AnnéeScolaireId);

            CreateTable(
                "dbo.Classes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 50),
                        Libelle = c.String(nullable: false, maxLength: 200),
                    })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.Etudiants",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Matricule = c.String(nullable: false, maxLength: 50),
                        Nom = c.String(nullable: false, maxLength: 100),
                        Prenom = c.String(nullable: false, maxLength: 100),
                    })
                .PrimaryKey(t => t.Id);
        }

        public override void Down()
        {
            DropForeignKey("dbo.Inscriptions", "EtudiantId", "dbo.Etudiants");
            DropForeignKey("dbo.Inscriptions", "ClasseId", "dbo.Classes");
            DropForeignKey("dbo.Inscriptions", "AnnéeScolaireId", "dbo.AnnéeScolaires");
            DropIndex("dbo.Inscriptions", new[] { "AnnéeScolaireId" });
            DropIndex("dbo.Inscriptions", new[] { "ClasseId" });
            DropIndex("dbo.Inscriptions", new[] { "EtudiantId" });
            DropTable("dbo.Etudiants");
            DropTable("dbo.Classes");
            DropTable("dbo.Inscriptions");
            DropTable("dbo.AnnéeScolaires");
        }
    }
}
