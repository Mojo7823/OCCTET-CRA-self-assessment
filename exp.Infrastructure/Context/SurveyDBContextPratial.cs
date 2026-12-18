using exp.Infrastructure.Entities;
using Ganss.Xss;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Web;

namespace exp.Infrastructure.Context
{
    public partial class SurveyDBContext : DbContext
    {
        public HtmlSanitizer sanitizer = new HtmlSanitizer();
        private readonly IHttpContextAccessor _http;

        public SurveyDBContext(DbContextOptions<SurveyDBContext> options,
            IHttpContextAccessor http) : base(options)
        {
            _http = http;
        }

        public int LanguageId =>
            (int)(_http.HttpContext?.Items["LanguageId"] ?? 0);

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Organisation>().HasQueryFilter(p => !(p.IsDeleted ?? false));
            modelBuilder.Entity<AspNetUser>().HasQueryFilter(p => !(p.IsDeleted ?? false));
            modelBuilder.Entity<SurveyTranslation>()
              .HasQueryFilter(x =>
                  x.LanguageId == LanguageId &&
                  x.Survey.SurveyVersions.Any(y =>
                      y.SurveyVersionsLanguages.Any(z =>
                          z.LanguageId == LanguageId &&
                          z.IsPublished)));

            modelBuilder.Entity<Survey>()
                .HasQueryFilter(x =>
                    x.SurveyVersions.Any(y =>
                        y.SurveyVersionsLanguages.Any(z =>
                            z.LanguageId == LanguageId &&
                            z.IsPublished)));
            modelBuilder.Entity<SectionTranslation>().HasQueryFilter(x => x.LanguageId == LanguageId);
            modelBuilder.Entity<AnnexTranslation>().HasQueryFilter(x => x.LanguageId == LanguageId);
            modelBuilder.Entity<LanguageTranslation>().HasQueryFilter(x => x.Displaylanguageid == LanguageId);
            modelBuilder.Entity<QuestionTranslation>().HasQueryFilter(x => x.LanguageId == LanguageId);
            modelBuilder.Entity<AnswearOptionTranslation>().HasQueryFilter(x => x.LanguageId == LanguageId);
            modelBuilder.Entity<AnswearTypeTranslation>().HasQueryFilter(x => x.LanguageId == LanguageId);
            modelBuilder.Entity<SurveyVersionsLanguage>().HasQueryFilter(x => x.LanguageId == LanguageId && x.IsPublished == true);
            modelBuilder.Entity<ActivitySectorsTransalation>().HasQueryFilter(x => x.LanguageId == LanguageId);
            modelBuilder.Entity<CountryTranslation>().HasQueryFilter(x => x.LanguageId == LanguageId);
            modelBuilder.Entity<ActivitySector>().HasQueryFilter(x => x.ActivitySectorsTransalations.Any(y => y.LanguageId == LanguageId));
            modelBuilder.Entity<Country>().HasQueryFilter(x => x.CountryTranslations.Any(y => y.LanguageId == LanguageId));

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(string))
                    {
                        modelBuilder.Entity(entityType.ClrType)
                                    .Property(property.Name)
                                    .HasConversion(
                                        new ValueConverter<string, string>(
                                            v => v, // Convert when saving (no change)
                                            v => HttpUtility.HtmlDecode(v) // Decode when loading
                                        )
                                    );
                    }
                }
            }
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
        {
            foreach (var entry in ChangeTracker.Entries())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                    case EntityState.Modified:
                        foreach (var property in entry.Properties)
                        {
                            if (property.CurrentValue is string currentValue)
                            {
                                sanitizer.AllowedTags.Clear(); // Reset allowed tags to default 

                                property.CurrentValue = sanitizer.Sanitize(currentValue);
                            }
                        }
                        break;
                }
            }
            var result = await base.SaveChangesAsync(cancellationToken);
            return result;
        }

    }
}
