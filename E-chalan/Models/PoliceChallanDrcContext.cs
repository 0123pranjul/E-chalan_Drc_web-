using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace E_chalan.Models;

public partial class PoliceChallanDrcContext : DbContext
{
    

    public PoliceChallanDrcContext(DbContextOptions<PoliceChallanDrcContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblChallanCategory> TblChallanCategories { get; set; }

    public virtual DbSet<TblChallanPayment> TblChallanPayments { get; set; }

    public virtual DbSet<TblChallanSubCategory> TblChallanSubCategories { get; set; }

    public virtual DbSet<TblChallanTypeMaster> TblChallanTypeMasters { get; set; }

    public virtual DbSet<TblHeadquarter> TblHeadquarters { get; set; }

    public virtual DbSet<TblMenuPerm> TblMenuPerms { get; set; }

    public virtual DbSet<TblModesOfPayment> TblModesOfPayments { get; set; }

    public virtual DbSet<TblPoliceRegistration> TblPoliceRegistrations { get; set; }

    public virtual DbSet<TblPoliceStationRegistration> TblPoliceStationRegistrations { get; set; }

    public virtual DbSet<TblPopupMenu> TblPopupMenus { get; set; }

    public virtual DbSet<TblRoleMaster> TblRoleMasters { get; set; }

    public virtual DbSet<TblUserMaster> TblUserMasters { get; set; }

    public virtual DbSet<TblUserRole> TblUserRoles { get; set; }

    public virtual DbSet<TblVehicleChallanList> TblVehicleChallanLists { get; set; }

    public virtual DbSet<TblZoneMaster> TblZoneMasters { get; set; }
    public virtual DbSet<tbl_post_registration> tbl_post_registrations { get; set; }
    public virtual DbSet<tbl_device_information> tbl_device_informations { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=192.168.2.54;Port=5433;Database=police_challan_drc;Username=postgres;Password=pass@123;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblChallanCategory>(entity =>
        {
            entity.HasKey(e => e.ChallanCategoryId).HasName("tbl_challan_category_pkey");

            entity.ToTable("tbl_challan_category");

            entity.Property(e => e.ChallanCategoryId).HasColumnName("challan_category_id");
            entity.Property(e => e.ChallanCategoryName)
                .HasColumnType("character varying")
                .HasColumnName("challan_category_name");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("character varying")
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_date");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("character varying")
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_date");
        });

        modelBuilder.Entity<TblChallanPayment>(entity =>
        {
            entity.HasKey(e => e.ChallanPaymentId).HasName("tbl_challan_payment_pkey");

            entity.ToTable("tbl_challan_payment");

            entity.Property(e => e.ChallanPaymentId).HasColumnName("challan_payment_id");
            entity.Property(e => e.ChallanNo)
                .HasColumnType("character varying")
                .HasColumnName("challan_no");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("character varying")
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_date");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.PaymentAmount)
                .HasPrecision(14, 2)
                .HasColumnName("payment_amount");
            entity.Property(e => e.PaymentModeId).HasColumnName("payment_mode_id");
            entity.Property(e => e.PaymentStatus)
                .HasColumnType("character varying")
                .HasColumnName("payment_status");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("character varying")
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_date");

            entity.HasOne(d => d.ChallanNoNavigation).WithMany(p => p.TblChallanPayments)
                .HasForeignKey(d => d.ChallanNo)
                .HasConstraintName("tbl_challan_payment_challan_no_fkey");

            entity.HasOne(d => d.PaymentMode).WithMany(p => p.TblChallanPayments)
                .HasForeignKey(d => d.PaymentModeId)
                .HasConstraintName("tbl_challan_payment_payment_mode_id_fkey");
        });

        modelBuilder.Entity<TblChallanSubCategory>(entity =>
        {
            entity.HasKey(e => e.ChallanSubCategoryId).HasName("tbl_challan_sub_category_pkey");

            entity.ToTable("tbl_challan_sub_category");

            entity.Property(e => e.ChallanSubCategoryId).HasColumnName("challan_sub_category_id");
            entity.Property(e => e.ChallanCategoryId).HasColumnName("challan_category_id");
            entity.Property(e => e.ChallanSubCategoryName)
                .HasColumnType("character varying")
                .HasColumnName("challan_sub_category_name");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("character varying")
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_date");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("character varying")
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_date");

            entity.HasOne(d => d.ChallanCategory).WithMany(p => p.TblChallanSubCategories)
                .HasForeignKey(d => d.ChallanCategoryId)
                .HasConstraintName("tbl_challan_sub_category_challan_category_id_fkey");
        });

        modelBuilder.Entity<TblChallanTypeMaster>(entity =>
        {
            entity.HasKey(e => e.ChallanTypeId).HasName("tbl_challan_type_master_pkey");

            entity.ToTable("tbl_challan_type_master");

            entity.Property(e => e.ChallanTypeId).HasColumnName("challan_type_id");
            entity.Property(e => e.ChallanCategoryId).HasColumnName("challan_category_id");
            entity.Property(e => e.ChallanSubCategoryId).HasColumnName("challan_sub_category_id");
            entity.Property(e => e.ChallanTypeName)
                .HasColumnType("character varying")
                .HasColumnName("challan_type_name");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("character varying")
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_date");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.MaxAmount)
                .HasPrecision(14, 2)
                .HasColumnName("max_amount");
            entity.Property(e => e.MinAmount)
                .HasPrecision(14, 2)
                .HasColumnName("min_amount");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("character varying")
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_date");

            entity.HasOne(d => d.ChallanCategory).WithMany(p => p.TblChallanTypeMasters)
                .HasForeignKey(d => d.ChallanCategoryId)
                .HasConstraintName("tbl_challan_type_master_challan_category_id_fkey");

            entity.HasOne(d => d.ChallanSubCategory).WithMany(p => p.TblChallanTypeMasters)
                .HasForeignKey(d => d.ChallanSubCategoryId)
                .HasConstraintName("tbl_challan_type_master_challan_sub_category_id_fkey");
        });

        modelBuilder.Entity<TblHeadquarter>(entity =>
        {
            entity.HasKey(e => e.HeadquarterId).HasName("tbl_headquarter_pkey");

            entity.ToTable("tbl_headquarter");

            entity.Property(e => e.HeadquarterId).HasColumnName("headquarter_id");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("character varying")
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_date");
            entity.Property(e => e.HeadquarterName)
                .HasColumnType("character varying")
                .HasColumnName("headquarter_name");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("character varying")
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_date");
        });

        modelBuilder.Entity<TblMenuPerm>(entity =>
        {
            entity.HasKey(e => e.PermissionId).HasName("tbl_menu_perm_pkey");

            entity.ToTable("tbl_menu_perm");

            entity.HasIndex(e => new { e.RoleId, e.MenuId }, "tbl_menu_perm_role_id_menu_id_key").IsUnique();

            entity.Property(e => e.PermissionId).HasColumnName("permission_id");
            entity.Property(e => e.CanDelete)
                .HasDefaultValueSql("false")
                .HasColumnName("can_delete");
            entity.Property(e => e.CanRead)
                .HasDefaultValueSql("false")
                .HasColumnName("can_read");
            entity.Property(e => e.CanWrite)
                .HasDefaultValueSql("false")
                .HasColumnName("can_write");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("character varying")
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_date");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("true")
                .HasColumnName("is_active");
            entity.Property(e => e.MenuId).HasColumnName("menu_id");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("character varying")
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_date");

            entity.HasOne(d => d.Menu).WithMany(p => p.TblMenuPerms)
                .HasForeignKey(d => d.MenuId)
                .HasConstraintName("tbl_menu_perm_menu_id_fkey");

            entity.HasOne(d => d.Role).WithMany(p => p.TblMenuPerms)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("tbl_menu_perm_role_id_fkey");
        });

        modelBuilder.Entity<TblModesOfPayment>(entity =>
        {
            entity.HasKey(e => e.PaymentModeId).HasName("tbl_modes_of_payment_pkey");

            entity.ToTable("tbl_modes_of_payment");

            entity.Property(e => e.PaymentModeId).HasColumnName("payment_mode_id");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("character varying")
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_date");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.PaymentModeName)
                .HasColumnType("character varying")
                .HasColumnName("payment_mode_name");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("character varying")
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_date");
        });

        modelBuilder.Entity<TblPoliceRegistration>(entity =>
        {
            entity.HasKey(e => e.PoliceId).HasName("tbl_police_registration_pkey");

            entity.ToTable("tbl_police_registration");

            entity.Property(e => e.PoliceId).HasColumnName("police_id");
            entity.Property(e => e.Address)
                .HasColumnType("character varying")
                .HasColumnName("address");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("character varying")
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_date");
            entity.Property(e => e.DeviceId)
                .HasColumnType("character varying")
                .HasColumnName("device_id");
            entity.Property(e => e.EmailId)
                .HasColumnType("character varying")
                .HasColumnName("email_id");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.MobileNo)
                .HasColumnType("character varying")
                .HasColumnName("mobile_no");
            entity.Property(e => e.Name)
                .HasColumnType("character varying")
                .HasColumnName("name");
            entity.Property(e => e.Password)
                .HasColumnType("character varying")
                .HasColumnName("password");
            entity.Property(e => e.PoliceStationId).HasColumnName("police_station_id");
            entity.Property(e => e.Token)
                .HasColumnType("character varying")
                .HasColumnName("token");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("character varying")
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_date");
            entity.Property(e => e.Username)
                .HasColumnType("character varying")
                .HasColumnName("username");

            entity.HasOne(d => d.PoliceStation).WithMany(p => p.TblPoliceRegistrations)
                .HasForeignKey(d => d.PoliceStationId)
                .HasConstraintName("tbl_police_registration_police_station_id_fkey");
        });

        modelBuilder.Entity<TblPoliceStationRegistration>(entity =>
        {
            entity.HasKey(e => e.PoliceStationId).HasName("tbl_police_station_registration_pkey");

            entity.ToTable("tbl_police_station_registration");

            entity.HasIndex(e => e.StationName, "tbl_police_station_registration_station_name_key").IsUnique();

            entity.Property(e => e.PoliceStationId).HasColumnName("police_station_id");
            entity.Property(e => e.Address)
                .HasColumnType("character varying")
                .HasColumnName("address");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("character varying")
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_date");
            entity.Property(e => e.EmailId)
                .HasColumnType("character varying")
                .HasColumnName("email_id");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.Latitude).HasColumnName("latitude");
            entity.Property(e => e.Longitude).HasColumnName("longitude");
            entity.Property(e => e.MobileNo)
                .HasColumnType("character varying")
                .HasColumnName("mobile_no");
            entity.Property(e => e.StationName)
                .HasColumnType("character varying")
                .HasColumnName("station_name");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("character varying")
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_date");
            entity.Property(e => e.ZoneId).HasColumnName("zone_id");

            entity.HasOne(d => d.Zone).WithMany(p => p.TblPoliceStationRegistrations)
                .HasForeignKey(d => d.ZoneId)
                .HasConstraintName("tbl_police_station_registration_zone_id_fkey");
        });

        modelBuilder.Entity<TblPopupMenu>(entity =>
        {
            entity.HasKey(e => e.MenuId).HasName("tbl_popup_menu_pkey");

            entity.ToTable("tbl_popup_menu");

            entity.Property(e => e.MenuId).HasColumnName("menu_id");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("character varying")
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_date");
            entity.Property(e => e.Href)
                .HasMaxLength(200)
                .HasColumnName("href");
            entity.Property(e => e.Icon)
                .HasMaxLength(100)
                .HasColumnName("icon");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("true")
                .HasColumnName("is_active");
            entity.Property(e => e.MenuName)
                .HasMaxLength(100)
                .HasColumnName("menu_name");
            entity.Property(e => e.ParentId).HasColumnName("parent_id");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("character varying")
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_date");
        });

        modelBuilder.Entity<TblRoleMaster>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("tbl_role_master_pkey");

            entity.ToTable("tbl_role_master");

            entity.HasIndex(e => e.RoleName, "tbl_role_master_role_name_key").IsUnique();

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("character varying")
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_date");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("true")
                .HasColumnName("is_active");
            entity.Property(e => e.RoleName)
                .HasMaxLength(50)
                .HasColumnName("role_name");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("character varying")
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_date");
        });

        modelBuilder.Entity<TblUserMaster>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("tbl_user_master_pkey");

            entity.ToTable("tbl_user_master");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Address)
                .HasColumnType("character varying")
                .HasColumnName("address");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("character varying")
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_date");
            entity.Property(e => e.EmailId)
                .HasColumnType("character varying")
                .HasColumnName("email_id");
            entity.Property(e => e.HeadquarterId).HasColumnName("headquarter_id");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.MobileNo)
                .HasColumnType("character varying")
                .HasColumnName("mobile_no");
            entity.Property(e => e.Name)
                .HasColumnType("character varying")
                .HasColumnName("name");
            entity.Property(e => e.Password)
                .HasColumnType("character varying")
                .HasColumnName("password");
            entity.Property(e => e.PoliceStationId).HasColumnName("police_station_id");
            entity.Property(e => e.Token)
                .HasColumnType("character varying")
                .HasColumnName("token");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("character varying")
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_date");
            entity.Property(e => e.Username)
                .HasColumnType("character varying")
                .HasColumnName("username");
            entity.Property(e => e.ZoneId).HasColumnName("zone_id");

            entity.HasOne(d => d.Headquarter).WithMany(p => p.TblUserMasters)
                .HasForeignKey(d => d.HeadquarterId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_user_headquarter");

            entity.HasOne(d => d.PoliceStation).WithMany(p => p.TblUserMasters)
                .HasForeignKey(d => d.PoliceStationId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_user_policestation");

            entity.HasOne(d => d.Zone).WithMany(p => p.TblUserMasters)
                .HasForeignKey(d => d.ZoneId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_user_zone");
        });

        modelBuilder.Entity<TblUserRole>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.RoleId }).HasName("tbl_user_roles_pkey");

            entity.ToTable("tbl_user_roles");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("character varying")
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_date");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("true")
                .HasColumnName("is_active");
            entity.Property(e => e.Parentid).HasColumnName("parentid");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("character varying")
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_date");

            entity.HasOne(d => d.Parent).WithMany(p => p.TblUserRoleParents)
                .HasForeignKey(d => d.Parentid)
                .HasConstraintName("fk_parent_role");

            entity.HasOne(d => d.Role).WithMany(p => p.TblUserRoles)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tbl_user_roles_role_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.TblUserRoleUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tbl_user_roles_user_id_fkey");
        });

        modelBuilder.Entity<TblVehicleChallanList>(entity =>
        {
            entity.HasKey(e => e.ChallanNo).HasName("tbl_vehicle_challan_list_pkey");

            entity.ToTable("tbl_vehicle_challan_list");

            entity.Property(e => e.ChallanNo)
                .HasColumnType("character varying")
                .HasColumnName("challan_no");
            entity.Property(e => e.Amount)
                .HasPrecision(14, 2)
                .HasColumnName("amount");
            entity.Property(e => e.Audio)
                .HasColumnType("character varying")
                .HasColumnName("audio");
            entity.Property(e => e.ChallanTypeId).HasColumnName("challan_type_id");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("character varying")
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_date");
            entity.Property(e => e.DlNo)
                .HasColumnType("character varying")
                .HasColumnName("dl_no");
            entity.Property(e => e.InvoiceType)
                .HasColumnType("character varying")
                .HasColumnName("invoice_type");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.MobileNo)
                .HasColumnType("character varying")
                .HasColumnName("mobile_no");
            entity.Property(e => e.PaymentStatus)
                .HasColumnType("character varying")
                .HasColumnName("payment_status");
            entity.Property(e => e.Photo)
                .HasColumnType("character varying")
                .HasColumnName("photo");
            entity.Property(e => e.RcNo)
                .HasColumnType("character varying")
                .HasColumnName("rc_no");
            entity.Property(e => e.Sno)
                .ValueGeneratedOnAdd()
                .HasColumnName("sno");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("character varying")
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_date");
            entity.Property(e => e.VehicleNo)
                .HasColumnType("character varying")
                .HasColumnName("vehicle_no");
            entity.Property(e => e.Video)
                .HasColumnType("character varying")
                .HasColumnName("video");
            entity.Property(e => e.ViolatorName)
                .HasColumnType("character varying")
                .HasColumnName("violator_name");
            entity.Property(e => e.ZoneId).HasColumnName("zone_id");

            entity.HasOne(d => d.ChallanType).WithMany(p => p.TblVehicleChallanLists)
                .HasForeignKey(d => d.ChallanTypeId)
                .HasConstraintName("tbl_vehicle_challan_list_challan_type_id_fkey");

            entity.HasOne(d => d.Zone).WithMany(p => p.TblVehicleChallanLists)
                .HasForeignKey(d => d.ZoneId)
                .HasConstraintName("tbl_vehicle_challan_list_zone_id_fkey");
        });

        modelBuilder.Entity<TblZoneMaster>(entity =>
        {
            entity.HasKey(e => e.ZoneId).HasName("tbl_zone_master_pkey");

            entity.ToTable("tbl_zone_master");

            entity.Property(e => e.ZoneId).HasColumnName("zone_id");
            entity.Property(e => e.CreatedBy)
                .HasColumnType("character varying")
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_date");
            entity.Property(e => e.HeadquarterId).HasColumnName("headquarter_id");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.UpdatedBy)
                .HasColumnType("character varying")
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_date");
            entity.Property(e => e.ZoneName)
                .HasColumnType("character varying")
                .HasColumnName("zone_name");

            entity.HasOne(d => d.Headquarter).WithMany(p => p.TblZoneMasters)
                .HasForeignKey(d => d.HeadquarterId)
                .HasConstraintName("fk_headquarter");
        });


        modelBuilder.Entity<tbl_post_registration>(entity =>
        {
            entity.HasKey(e => e.post_id);
            entity.Property(e => e.created_date)
              .HasColumnType("timestamp without time zone")
              .HasColumnName("created_date"); 
            entity.Property(e => e.updated_date)
              .HasColumnType("timestamp without time zone")
              .HasColumnName("updated_date");
            modelBuilder.Entity<tbl_post_registration>()
    .HasOne(p => p.TblPoliceStationRegistration)
    .WithMany()
    .HasForeignKey(p => p.police_station_id);

        });

        modelBuilder.Entity<tbl_device_information>(entity =>
        {
            entity.HasKey(e => e.srno);
            entity.Property(e => e.created_date)
              .HasColumnType("timestamp without time zone")
              .HasColumnName("created_date");
            entity.Property(e => e.updated_date)
              .HasColumnType("timestamp without time zone")
              .HasColumnName("updated_date");


        });


        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
