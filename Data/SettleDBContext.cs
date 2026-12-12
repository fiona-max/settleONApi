using Microsoft.EntityFrameworkCore;
using SettleON.Api.Models;

namespace SettleON.Api.Data;

public class SettleDbContext : DbContext
{
    public SettleDbContext(DbContextOptions<SettleDbContext> options)
        : base(options)
    {
    }

    public DbSet<SettlementResource> SettlementResources => Set<SettlementResource>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed initial Ottawa/Ontario settlement resources
        modelBuilder.Entity<SettlementResource>().HasData(
            new SettlementResource
            {
                Id = 1,
                TitleEn = "Social Insurance Number (SIN) Application",
                TitleFr = "Demande de numéro d'assurance sociale (NAS)",
                SummaryEn = "Apply online or in person at Service Canada to legally work and access government benefits in Canada.",
                SummaryFr = "Faites une demande en ligne ou en personne à Service Canada pour travailler légalement et accéder aux prestations.",
                Category = ResourceCategory.DocumentsAndId,
                City = "OntarioWide",
                OfficialUrl = "https://www.canada.ca/en/employment-social-development/services/sin.html",
                EligibleStatuses =
                [
                    ImmigrationStatus.PermanentResidentEconomic,
                    ImmigrationStatus.PermanentResidentFamilyOrRefugee,
                    ImmigrationStatus.WorkPermit,
                    ImmigrationStatus.StudyPermit,
                    ImmigrationStatus.ProtectedPerson
                ],
                MaxMonthsSinceArrival = null,
                RequiresChildren = false,
                LastVerified = new DateOnly(2026, 12, 1)
            },
            new SettlementResource
            {
                Id = 2,
                TitleEn = "LINC / CLIC Free Language Assessment (Ottawa)",
                TitleFr = "Évaluation linguistique gratuite LINC / CLIC (Ottawa)",
                SummaryEn = "Federally funded English and French language training for eligible permanent residents and protected persons.",
                SummaryFr = "Formation linguistique gratuite en anglais et en français financée par le gouvernement fédéral.",
                Category = ResourceCategory.LanguageTraining,
                City = "Ottawa",
                OfficialUrl = "https://www.canada.ca/en/immigration-refugees-citizenship/services/new-immigrants/new-life-canada/improve-english-french.html",
                EligibleStatuses =
                [
                    ImmigrationStatus.PermanentResidentEconomic,
                    ImmigrationStatus.PermanentResidentFamilyOrRefugee,
                    ImmigrationStatus.ProtectedPerson
                ],
                MaxMonthsSinceArrival = 72, // 6-year eligibility window for economic PRs
                RequiresChildren = false,
                LastVerified = new DateOnly(2026, 12, 1)
            },
            new SettlementResource
            {
                Id = 3,
                TitleEn = "City of Ottawa Child Care Fee Subsidy",
                TitleFr = "Subvention pour frais de garde d'enfants de la Ville d'Ottawa",
                SummaryEn = "Financial assistance to help eligible Ottawa families cover licensed child care costs.",
                SummaryFr = "Aide financière pour aider les familles admissibles d'Ottawa à payer les frais de garde agréés.",
                Category = ResourceCategory.FamilyAndChildcare,
                City = "Ottawa",
                OfficialUrl = "https://ottawa.ca/en/family-and-social-services/childrens-services/get-help-paying-child-care",
                EligibleStatuses =
                [
                    ImmigrationStatus.PermanentResidentEconomic,
                    ImmigrationStatus.PermanentResidentFamilyOrRefugee,
                    ImmigrationStatus.WorkPermit,
                    ImmigrationStatus.StudyPermit,
                    ImmigrationStatus.ProtectedPerson
                ],
                MaxMonthsSinceArrival = null,
                RequiresChildren = true,
                LastVerified = new DateOnly(2026, 12, 1)
            }
        );
    }
}