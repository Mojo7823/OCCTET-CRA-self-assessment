using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using exp.Infrastructure.Entities;

namespace exp.Infrastructure.Context;

public partial class SurveyDBContext : DbContext
{
    public SurveyDBContext(DbContextOptions<SurveyDBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ActivitySector> ActivitySectors { get; set; }

    public virtual DbSet<ActivitySectorsTransalation> ActivitySectorsTransalations { get; set; }

    public virtual DbSet<Annex> Annexes { get; set; }

    public virtual DbSet<AnnexTranslation> AnnexTranslations { get; set; }

    public virtual DbSet<AnswearOption> AnswearOptions { get; set; }

    public virtual DbSet<AnswearOptionFollowupQuestion> AnswearOptionFollowupQuestions { get; set; }

    public virtual DbSet<AnswearOptionTranslation> AnswearOptionTranslations { get; set; }

    public virtual DbSet<AnswearType> AnswearTypes { get; set; }

    public virtual DbSet<AnswearTypeTranslation> AnswearTypeTranslations { get; set; }

    public virtual DbSet<AspNetRole> AspNetRoles { get; set; }

    public virtual DbSet<AspNetRoleClaim> AspNetRoleClaims { get; set; }

    public virtual DbSet<AspNetUser> AspNetUsers { get; set; }

    public virtual DbSet<AspNetUserClaim> AspNetUserClaims { get; set; }

    public virtual DbSet<AspNetUserLogin> AspNetUserLogins { get; set; }

    public virtual DbSet<AspNetUserRole> AspNetUserRoles { get; set; }

    public virtual DbSet<AspNetUserToken> AspNetUserTokens { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<CountryTranslation> CountryTranslations { get; set; }

    public virtual DbSet<DeliveryCountry> DeliveryCountries { get; set; }

    public virtual DbSet<Language> Languages { get; set; }

    public virtual DbSet<LanguageTranslation> LanguageTranslations { get; set; }

    public virtual DbSet<Organisation> Organisations { get; set; }

    public virtual DbSet<OrganisationSector> OrganisationSectors { get; set; }

    public virtual DbSet<OrganisationSurvey> OrganisationSurveys { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<QuestionAnnex> QuestionAnnexes { get; set; }

    public virtual DbSet<QuestionTranslation> QuestionTranslations { get; set; }

    public virtual DbSet<Section> Sections { get; set; }

    public virtual DbSet<SectionTranslation> SectionTranslations { get; set; }

    public virtual DbSet<Survey> Surveys { get; set; }

    public virtual DbSet<SurveyResponse> SurveyResponses { get; set; }

    public virtual DbSet<SurveyTranslation> SurveyTranslations { get; set; }

    public virtual DbSet<SurveyType> SurveyTypes { get; set; }

    public virtual DbSet<SurveyVersion> SurveyVersions { get; set; }

    public virtual DbSet<SurveyVersionsLanguage> SurveyVersionsLanguages { get; set; }

    public virtual DbSet<VwOrganisationResult> VwOrganisationResults { get; set; }

    public virtual DbSet<VwOrgannisationsReport> VwOrgannisationsReports { get; set; }

    public virtual DbSet<VwSectionReport> VwSectionReports { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ActivitySector>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("activity_sectors_pkey");

            entity.ToTable("activity_sectors", "org");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ActivitySectorId).HasColumnName("activity_sector_id");

            entity.HasOne(d => d.ActivitySectorNavigation).WithMany(p => p.InverseActivitySectorNavigation)
                .HasForeignKey(d => d.ActivitySectorId)
                .HasConstraintName("activity_sectors_activity_sector_id_fkey");
        });

        modelBuilder.Entity<ActivitySectorsTransalation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("activity_sectors_transalations_pkey");

            entity.ToTable("activity_sectors_transalations", "translation");

            entity.HasIndex(e => new { e.ActivitySectorId, e.LanguageId }, "idx_sector_trans");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.ActivitySectorId).HasColumnName("activity_sector_id");
            entity.Property(e => e.Exemples).HasColumnName("exemples");
            entity.Property(e => e.LanguageId).HasColumnName("language_id");
            entity.Property(e => e.Name)
                .HasMaxLength(500)
                .HasColumnName("name");

            entity.HasOne(d => d.ActivitySector).WithMany(p => p.ActivitySectorsTransalations)
                .HasForeignKey(d => d.ActivitySectorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("activity_sectors_transalations_activity_sector_id_fkey");

            entity.HasOne(d => d.Language).WithMany(p => p.ActivitySectorsTransalations)
                .HasForeignKey(d => d.LanguageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("activity_sectors_transalations_language_id_fkey");
        });

        modelBuilder.Entity<Annex>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("annexes_pkey");

            entity.ToTable("annexes", "surveys");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(450)
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_date");
        });

        modelBuilder.Entity<AnnexTranslation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("annex_translations_pkey");

            entity.ToTable("annex_translations", "translation");

            entity.HasIndex(e => new { e.AnnexId, e.LanguageId }, "uq_annex_translation").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.AnnexId).HasColumnName("annex_id");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.LanguageId).HasColumnName("language_id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");

            entity.HasOne(d => d.Annex).WithMany(p => p.AnnexTranslations)
                .HasForeignKey(d => d.AnnexId)
                .HasConstraintName("fk_annex_translations_annex");

            entity.HasOne(d => d.Language).WithMany(p => p.AnnexTranslations)
                .HasForeignKey(d => d.LanguageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_annex_translations_language");
        });

        modelBuilder.Entity<AnswearOption>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("answear_options_pkey");

            entity.ToTable("answear_options", "surveys");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.ContentTag).HasColumnName("content_tag");
            entity.Property(e => e.OrderIndex).HasColumnName("order_index");
            entity.Property(e => e.QuestionId).HasColumnName("question_id");
            entity.Property(e => e.Value).HasColumnName("value");

            entity.HasOne(d => d.Question).WithMany(p => p.AnswearOptions)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("fk_answear_options_question");
        });

        modelBuilder.Entity<AnswearOptionFollowupQuestion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("answear_option_followup_questions_pkey");

            entity.ToTable("answear_option_followup_questions", "surveys");

            entity.HasIndex(e => new { e.AnswearOptionId, e.QuestionId }, "uq_option_question").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AnswearOptionId).HasColumnName("answear_option_id");
            entity.Property(e => e.QuestionId).HasColumnName("question_id");

            entity.HasOne(d => d.AnswearOption).WithMany(p => p.AnswearOptionFollowupQuestions)
                .HasForeignKey(d => d.AnswearOptionId)
                .HasConstraintName("fk_followup_option");

            entity.HasOne(d => d.Question).WithMany(p => p.AnswearOptionFollowupQuestions)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("fk_followup_question");
        });

        modelBuilder.Entity<AnswearOptionTranslation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("answear_option_translations_pkey");

            entity.ToTable("answear_option_translations", "translation");

            entity.HasIndex(e => new { e.AnswearOptionId, e.LanguageId }, "uq_answear_option_translation").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.AnswearOptionId).HasColumnName("answear_option_id");
            entity.Property(e => e.Explanations).HasColumnName("explanations");
            entity.Property(e => e.LanguageId).HasColumnName("language_id");
            entity.Property(e => e.Recommendation).HasColumnName("recommendation");
            entity.Property(e => e.Text)
                .HasMaxLength(255)
                .HasColumnName("text");

            entity.HasOne(d => d.AnswearOption).WithMany(p => p.AnswearOptionTranslations)
                .HasForeignKey(d => d.AnswearOptionId)
                .HasConstraintName("fk_answear_option_translations_option");

            entity.HasOne(d => d.Language).WithMany(p => p.AnswearOptionTranslations)
                .HasForeignKey(d => d.LanguageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_answear_option_translations_language");
        });

        modelBuilder.Entity<AnswearType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("answear_types_pkey");

            entity.ToTable("answear_types", "surveys");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Icon)
                .HasMaxLength(255)
                .HasColumnName("icon");
            entity.Property(e => e.Type)
                .HasMaxLength(255)
                .HasColumnName("type");
        });

        modelBuilder.Entity<AnswearTypeTranslation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("answear_type_translations_pkey");

            entity.ToTable("answear_type_translations", "translation");

            entity.HasIndex(e => new { e.AnswearTypeId, e.LanguageId }, "uq_answear_type_translation").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.AnswearTypeId).HasColumnName("answear_type_id");
            entity.Property(e => e.LanguageId).HasColumnName("language_id");
            entity.Property(e => e.Type)
                .HasMaxLength(255)
                .HasColumnName("type");

            entity.HasOne(d => d.AnswearType).WithMany(p => p.AnswearTypeTranslations)
                .HasForeignKey(d => d.AnswearTypeId)
                .HasConstraintName("fk_answear_type_translations_answear_type");

            entity.HasOne(d => d.Language).WithMany(p => p.AnswearTypeTranslations)
                .HasForeignKey(d => d.LanguageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_answear_type_translations_language");
        });

        modelBuilder.Entity<AspNetRole>(entity =>
        {
            entity.ToTable("AspNetRoles", "auth");

            entity.HasIndex(e => e.NormalizedName, "RoleNameIndex").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.NormalizedName).HasMaxLength(256);
        });

        modelBuilder.Entity<AspNetRoleClaim>(entity =>
        {
            entity.ToTable("AspNetRoleClaims", "auth");

            entity.HasIndex(e => e.RoleId, "IX_AspNetRoleClaims_RoleId");

            entity.HasOne(d => d.Role).WithMany(p => p.AspNetRoleClaims).HasForeignKey(d => d.RoleId);
        });

        modelBuilder.Entity<AspNetUser>(entity =>
        {
            entity.ToTable("AspNetUsers", "auth");

            entity.HasIndex(e => e.NormalizedEmail, "EmailIndex");

            entity.HasIndex(e => e.NormalizedUserName, "UserNameIndex").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
            entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
            entity.Property(e => e.UserName).HasMaxLength(256);
        });

        modelBuilder.Entity<AspNetUserClaim>(entity =>
        {
            entity.ToTable("AspNetUserClaims", "auth");

            entity.HasIndex(e => e.UserId, "IX_AspNetUserClaims_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserClaims).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AspNetUserLogin>(entity =>
        {
            entity.HasKey(e => new { e.LoginProvider, e.ProviderKey });

            entity.ToTable("AspNetUserLogins", "auth");

            entity.HasIndex(e => e.UserId, "IX_AspNetUserLogins_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserLogins).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AspNetUserRole>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.RoleId });

            entity.ToTable("AspNetUserRoles", "auth");

            entity.HasIndex(e => e.RoleId, "IX_AspNetUserRoles_RoleId");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");

            entity.HasOne(d => d.Role).WithMany(p => p.AspNetUserRoles).HasForeignKey(d => d.RoleId);

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserRoles).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AspNetUserToken>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name });

            entity.ToTable("AspNetUserTokens", "auth");

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserTokens).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("countries_pkey");

            entity.ToTable("countries", "org");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsEuropean).HasColumnName("is_european");
        });

        modelBuilder.Entity<CountryTranslation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("country_translations_pkey");

            entity.ToTable("country_translations", "translation");

            entity.HasIndex(e => new { e.CountryId, e.LanguageId }, "idx_country_trans");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CountryId).HasColumnName("country_id");
            entity.Property(e => e.LanguageId).HasColumnName("language_id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");

            entity.HasOne(d => d.Country).WithMany(p => p.CountryTranslations)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("country_translations_country_id_fkey");

            entity.HasOne(d => d.Language).WithMany(p => p.CountryTranslations)
                .HasForeignKey(d => d.LanguageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("country_translations_language_id_fkey");
        });

        modelBuilder.Entity<DeliveryCountry>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("delivery_countries_pkey");

            entity.ToTable("delivery_countries", "org");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CountryId).HasColumnName("country_id");
            entity.Property(e => e.OrganisationId).HasColumnName("organisation_id");

            entity.HasOne(d => d.Country).WithMany(p => p.DeliveryCountries)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("delivery_countries_country_id_fkey");

            entity.HasOne(d => d.Organisation).WithMany(p => p.DeliveryCountries)
                .HasForeignKey(d => d.OrganisationId)
                .HasConstraintName("delivery_countries_organisation_id_fkey");
        });

        modelBuilder.Entity<Language>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("languages_pkey");

            entity.ToTable("languages", "translation");

            entity.HasIndex(e => e.IsDefault, "idx_lang_default");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(10)
                .HasColumnName("code");
            entity.Property(e => e.Icon)
                .HasMaxLength(255)
                .HasColumnName("icon");
            entity.Property(e => e.IsDefault)
                .HasDefaultValue(false)
                .HasColumnName("is_default");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<LanguageTranslation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("language_translations_pkey");

            entity.ToTable("language_translations", "translation");

            entity.HasIndex(e => new { e.Languageid, e.Displaylanguageid }, "uq_language_display").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Displaylanguageid).HasColumnName("displaylanguageid");
            entity.Property(e => e.Languageid).HasColumnName("languageid");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");

            entity.HasOne(d => d.Displaylanguage).WithMany(p => p.LanguageTranslationDisplaylanguages)
                .HasForeignKey(d => d.Displaylanguageid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_displaylanguagetranslations_language");

            entity.HasOne(d => d.Language).WithMany(p => p.LanguageTranslationLanguages)
                .HasForeignKey(d => d.Languageid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_languagetranslations_language");
        });

        modelBuilder.Entity<Organisation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("organisations_pkey");

            entity.ToTable("organisations", "org");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AccessCode).HasColumnName("access_code");
            entity.Property(e => e.AccountId).HasColumnName("account_id");
            entity.Property(e => e.CompanySize)
                .HasMaxLength(200)
                .HasColumnName("company_size");
            entity.Property(e => e.ConfirmEmail).HasColumnName("confirm_email");
            entity.Property(e => e.ConfirmEmailCode)
                .HasMaxLength(100)
                .HasColumnName("confirm_email_code");
            entity.Property(e => e.ConfirmRegister).HasColumnName("confirm_register");
            entity.Property(e => e.ContactPersonEmail)
                .HasMaxLength(500)
                .HasColumnName("contact_person_email");
            entity.Property(e => e.ContactPersonName)
                .HasMaxLength(500)
                .HasColumnName("contact_person_name");
            entity.Property(e => e.ContactPersonRole)
                .HasMaxLength(200)
                .HasColumnName("contact_person_role");
            entity.Property(e => e.CountryId).HasColumnName("country_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Domain).HasColumnName("domain");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.Name)
                .HasMaxLength(500)
                .HasColumnName("name");
            entity.Property(e => e.OrganizationSurveyId).HasColumnName("organization_survey_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.Vat).HasColumnName("vat");

            entity.HasOne(d => d.Account).WithMany(p => p.Organisations)
                .HasForeignKey(d => d.AccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("organisations_account_id_fkey");

            entity.HasOne(d => d.Country).WithMany(p => p.Organisations)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("organisations_country_id_fkey");
        });

        modelBuilder.Entity<OrganisationSector>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("organisation_sectors_pkey");

            entity.ToTable("organisation_sectors", "org");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ActivitySectorId).HasColumnName("activity_sector_id");
            entity.Property(e => e.OrganisationId).HasColumnName("organisation_id");

            entity.HasOne(d => d.ActivitySector).WithMany(p => p.OrganisationSectors)
                .HasForeignKey(d => d.ActivitySectorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("organisation_sectors_activity_sector_id_fkey");

            entity.HasOne(d => d.Organisation).WithMany(p => p.OrganisationSectors)
                .HasForeignKey(d => d.OrganisationId)
                .HasConstraintName("organisation_sectors_organisation_id_fkey");
        });

        modelBuilder.Entity<OrganisationSurvey>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("organisation_surveys_pkey");

            entity.ToTable("organisation_surveys", "responses");

            entity.HasIndex(e => new { e.OrganisationId, e.SurveyVersionId, e.UpdatedAt }, "idx_org_srv_latest").IsDescending(false, false, true);

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.OrganisationId).HasColumnName("organisation_id");
            entity.Property(e => e.Result).HasColumnName("result");
            entity.Property(e => e.SurveyVersionId).HasColumnName("survey_version_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Organisation).WithMany(p => p.OrganisationSurveys)
                .HasForeignKey(d => d.OrganisationId)
                .HasConstraintName("organisation_surveys_organisation_id_fkey");

            entity.HasOne(d => d.SurveyVersion).WithMany(p => p.OrganisationSurveys)
                .HasForeignKey(d => d.SurveyVersionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("organisation_surveys_survey_version_id_fkey");
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("questions_pkey");

            entity.ToTable("questions", "surveys");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.AnswearTypeId).HasColumnName("answear_type_id");
            entity.Property(e => e.ContentTag).HasColumnName("content_tag");
            entity.Property(e => e.OrderIndex).HasColumnName("order_index");
            entity.Property(e => e.SectionId).HasColumnName("section_id");
            entity.Property(e => e.SurveyVersionId).HasColumnName("survey_version_id");

            entity.HasOne(d => d.AnswearType).WithMany(p => p.Questions)
                .HasForeignKey(d => d.AnswearTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_questions_answear_type");

            entity.HasOne(d => d.Section).WithMany(p => p.Questions)
                .HasForeignKey(d => d.SectionId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_questions_section");

            entity.HasOne(d => d.SurveyVersion).WithMany(p => p.Questions)
                .HasForeignKey(d => d.SurveyVersionId)
                .HasConstraintName("fk_questions_survey_version");
        });

        modelBuilder.Entity<QuestionAnnex>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("question_annexes_pkey");

            entity.ToTable("question_annexes", "surveys");

            entity.HasIndex(e => new { e.QuestionId, e.AnnexId }, "uq_question_annex").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.AnnexId).HasColumnName("annex_id");
            entity.Property(e => e.QuestionId).HasColumnName("question_id");

            entity.HasOne(d => d.Annex).WithMany(p => p.QuestionAnnexes)
                .HasForeignKey(d => d.AnnexId)
                .HasConstraintName("fk_question_annexes_annex");

            entity.HasOne(d => d.Question).WithMany(p => p.QuestionAnnexes)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("fk_question_annexes_question");
        });

        modelBuilder.Entity<QuestionTranslation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("question_translations_pkey");

            entity.ToTable("question_translations", "translation");

            entity.HasIndex(e => new { e.QuestionId, e.LanguageId }, "uq_question_translation").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasColumnName("description");
            entity.Property(e => e.LanguageId).HasColumnName("language_id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.QuestionId).HasColumnName("question_id");

            entity.HasOne(d => d.Language).WithMany(p => p.QuestionTranslations)
                .HasForeignKey(d => d.LanguageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_question_translations_language");

            entity.HasOne(d => d.Question).WithMany(p => p.QuestionTranslations)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("fk_question_translations_question");
        });

        modelBuilder.Entity<Section>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("sections_pkey");

            entity.ToTable("sections", "surveys");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.ContentTag).HasColumnName("content_tag");
            entity.Property(e => e.OrderIndex).HasColumnName("order_index");
            entity.Property(e => e.ParentSectionId).HasColumnName("parent_section_id");
            entity.Property(e => e.SurveyVersionId).HasColumnName("survey_version_id");

            entity.HasOne(d => d.ParentSection).WithMany(p => p.InverseParentSection)
                .HasForeignKey(d => d.ParentSectionId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_sections_parent");

            entity.HasOne(d => d.SurveyVersion).WithMany(p => p.Sections)
                .HasForeignKey(d => d.SurveyVersionId)
                .HasConstraintName("fk_sections_survey_version");
        });

        modelBuilder.Entity<SectionTranslation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("section_translations_pkey");

            entity.ToTable("section_translations", "translation");

            entity.HasIndex(e => new { e.SectionId, e.LanguageId }, "uq_section_translation").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasColumnName("description");
            entity.Property(e => e.LanguageId).HasColumnName("language_id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.SectionId).HasColumnName("section_id");

            entity.HasOne(d => d.Language).WithMany(p => p.SectionTranslations)
                .HasForeignKey(d => d.LanguageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_section_translations_language");

            entity.HasOne(d => d.Section).WithMany(p => p.SectionTranslations)
                .HasForeignKey(d => d.SectionId)
                .HasConstraintName("fk_section_translations_section");
        });

        modelBuilder.Entity<Survey>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("surveys_pkey");

            entity.ToTable("surveys", "surveys");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.ContentTag).HasColumnName("content_tag");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(450)
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_on");
            entity.Property(e => e.IsPublic)
                .HasDefaultValue(false)
                .HasColumnName("is_public");
            entity.Property(e => e.OrderIndex).HasColumnName("order_index");
            entity.Property(e => e.SurveyTypeId).HasColumnName("survey_type_id");

            entity.HasOne(d => d.SurveyType).WithMany(p => p.Surveys)
                .HasForeignKey(d => d.SurveyTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_surveys_survey_type");
        });

        modelBuilder.Entity<SurveyResponse>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("survey_responses_pkey");

            entity.ToTable("survey_responses", "responses");

            entity.HasIndex(e => new { e.QuestionId, e.OrganisationSurveyId }, "uq_survey_responses_question_id_survey_id").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Mentions).HasColumnName("mentions");
            entity.Property(e => e.OrganisationSurveyId).HasColumnName("organisation_survey_id");
            entity.Property(e => e.QuestionId).HasColumnName("question_id");
            entity.Property(e => e.Response).HasColumnName("response");
            entity.Property(e => e.UpdateAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("update_at");

            entity.HasOne(d => d.OrganisationSurvey).WithMany(p => p.SurveyResponses)
                .HasForeignKey(d => d.OrganisationSurveyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("survey_responses_organisation_survey_id_fkey");

            entity.HasOne(d => d.Question).WithMany(p => p.SurveyResponses)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("survey_responses_question_id_fkey");
        });

        modelBuilder.Entity<SurveyTranslation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("survey_translations_pkey");

            entity.ToTable("survey_translations", "translation");

            entity.HasIndex(e => new { e.SurveyId, e.LanguageId }, "uq_survey_translation").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasColumnName("description");
            entity.Property(e => e.Image).HasColumnName("image");
            entity.Property(e => e.LanguageId).HasColumnName("language_id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.SurveyId).HasColumnName("survey_id");

            entity.HasOne(d => d.Language).WithMany(p => p.SurveyTranslations)
                .HasForeignKey(d => d.LanguageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_survey_translations_language");

            entity.HasOne(d => d.Survey).WithMany(p => p.SurveyTranslations)
                .HasForeignKey(d => d.SurveyId)
                .HasConstraintName("fk_survey_translations_survey");
        });

        modelBuilder.Entity<SurveyType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("survey_types_pkey");

            entity.ToTable("survey_types", "surveys");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Icon)
                .HasMaxLength(255)
                .HasColumnName("icon");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false)
                .HasColumnName("is_deleted");
            entity.Property(e => e.JsonTemplate)
                .HasColumnType("json")
                .HasColumnName("json_template");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<SurveyVersion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("survey_versions_pkey");

            entity.ToTable("survey_versions", "surveys");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(450)
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_on");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.IsPublished)
                .HasDefaultValue(false)
                .HasColumnName("is_published");
            entity.Property(e => e.JsonResult)
                .HasColumnType("json")
                .HasColumnName("json_result");
            entity.Property(e => e.PublishedBy)
                .HasMaxLength(450)
                .HasColumnName("published_by");
            entity.Property(e => e.PublishedOn).HasColumnName("published_on");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.SurveyId).HasColumnName("survey_id");
            entity.Property(e => e.Version).HasColumnName("version");

            entity.HasOne(d => d.Survey).WithMany(p => p.SurveyVersions)
                .HasForeignKey(d => d.SurveyId)
                .HasConstraintName("fk_survey_versions_survey");
        });

        modelBuilder.Entity<SurveyVersionsLanguage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("survey_versions_languages_pkey");

            entity.ToTable("survey_versions_languages", "surveys");

            entity.HasIndex(e => new { e.SurveyVersionId, e.LanguageId }, "uq_survey_versions_languages").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.IsPublished)
                .HasDefaultValue(false)
                .HasColumnName("is_published");
            entity.Property(e => e.LanguageId).HasColumnName("language_id");
            entity.Property(e => e.SurveyVersionId).HasColumnName("survey_version_id");

            entity.HasOne(d => d.Language).WithMany(p => p.SurveyVersionsLanguages)
                .HasForeignKey(d => d.LanguageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_survey_versions_languages_language");

            entity.HasOne(d => d.SurveyVersion).WithMany(p => p.SurveyVersionsLanguages)
                .HasForeignKey(d => d.SurveyVersionId)
                .HasConstraintName("fk_survey_versions_languages_survey_version");
        });

        modelBuilder.Entity<VwOrganisationResult>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_organisation_results", "responses");

            entity.Property(e => e.ActivitySectorId).HasColumnName("activity_sector_id");
            entity.Property(e => e.ActivitySectorName)
                .HasMaxLength(500)
                .HasColumnName("activity_sector_name");
            entity.Property(e => e.CompanySize)
                .HasMaxLength(200)
                .HasColumnName("company_size");
            entity.Property(e => e.CountryId).HasColumnName("country_id");
            entity.Property(e => e.CountryName)
                .HasMaxLength(50)
                .HasColumnName("country_name");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.OrganisationId).HasColumnName("organisation_id");
            entity.Property(e => e.OrganisationName)
                .HasMaxLength(500)
                .HasColumnName("organisation_name");
            entity.Property(e => e.Result).HasColumnName("result");
            entity.Property(e => e.SurveyContentTag).HasColumnName("survey_content_tag");
            entity.Property(e => e.SurveyId).HasColumnName("survey_id");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<VwOrgannisationsReport>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_organnisations_report", "org");

            entity.Property(e => e.ActivitySectorId).HasColumnName("activity_sector_id");
            entity.Property(e => e.ActivitySectorName)
                .HasMaxLength(500)
                .HasColumnName("activity_sector_name");
            entity.Property(e => e.CompanySize)
                .HasMaxLength(200)
                .HasColumnName("company_size");
            entity.Property(e => e.CountryId).HasColumnName("country_id");
            entity.Property(e => e.CountryName)
                .HasMaxLength(50)
                .HasColumnName("country_name");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(500)
                .HasColumnName("name");
        });

        modelBuilder.Entity<VwSectionReport>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_section_reports", "responses");

            entity.Property(e => e.ActivitySectorId).HasColumnName("activity_sector_id");
            entity.Property(e => e.CompanySize)
                .HasMaxLength(200)
                .HasColumnName("company_size");
            entity.Property(e => e.CountryId).HasColumnName("country_id");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.JsonResult)
                .HasColumnType("json")
                .HasColumnName("json_result");
            entity.Property(e => e.OrganisationId).HasColumnName("organisation_id");
            entity.Property(e => e.OrganisationSurveyId).HasColumnName("organisation_survey_id");
            entity.Property(e => e.QuestionContentTag).HasColumnName("question_content_tag");
            entity.Property(e => e.QuestionId).HasColumnName("question_id");
            entity.Property(e => e.Response).HasColumnName("response");
            entity.Property(e => e.Result).HasColumnName("result");
            entity.Property(e => e.SurveyContentTag).HasColumnName("survey_content_tag");
            entity.Property(e => e.SurveyVersionId).HasColumnName("survey_version_id");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
