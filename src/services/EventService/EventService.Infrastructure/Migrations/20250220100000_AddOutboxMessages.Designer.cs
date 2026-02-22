using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using EventService.Infrastructure.Persistence;

#nullable disable

namespace EventService.Infrastructure.Migrations;

[DbContext(typeof(EventDbContext))]
[Migration("20250220100000_AddOutboxMessages")]
partial class AddOutboxMessages
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.11");

        modelBuilder.Entity("EventService.Infrastructure.Persistence.EventEntity", b =>
        {
            b.Property<Guid>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("uniqueidentifier");
            b.Property<string>("Name")
                .IsRequired()
                .HasMaxLength(500)
                .HasColumnType("nvarchar(500)");
            b.Property<DateTime>("Date")
                .HasColumnType("datetime2");
            b.Property<string>("Location")
                .IsRequired()
                .HasMaxLength(500)
                .HasColumnType("nvarchar(500)");
            b.HasKey("Id");
            b.ToTable("Events");
        });

        modelBuilder.Entity("EventService.Infrastructure.Persistence.OutboxMessage", b =>
        {
            b.Property<Guid>("MessageId")
                .ValueGeneratedOnAdd()
                .HasColumnType("uniqueidentifier");
            b.Property<string>("Type")
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnType("nvarchar(200)");
            b.Property<string>("Payload")
                .IsRequired()
                .HasColumnType("nvarchar(max)");
            b.Property<DateTime>("OccurredAt")
                .HasColumnType("datetime2");
            b.Property<DateTime?>("ProcessedAt")
                .HasColumnType("datetime2");
            b.HasKey("MessageId");
            b.ToTable("OutboxMessages");
        });

        modelBuilder.Entity("EventService.Infrastructure.Persistence.ZoneEntity", b =>
        {
            b.Property<Guid>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("uniqueidentifier");
            b.Property<Guid>("EventId")
                .HasColumnType("uniqueidentifier");
            b.Property<string>("Name")
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnType("nvarchar(200)");
            b.Property<decimal>("Price")
                .HasPrecision(18, 2)
                .HasColumnType("decimal(18,2)");
            b.Property<int>("Capacity")
                .HasColumnType("int");
            b.HasKey("Id");
            b.HasIndex("EventId");
            b.ToTable("Zones");
        });

        modelBuilder.Entity("EventService.Infrastructure.Persistence.ZoneEntity", b =>
        {
            b.HasOne("EventService.Infrastructure.Persistence.EventEntity", "Event")
                .WithMany("Zones")
                .HasForeignKey("EventId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            b.Navigation("Event");
        });

        modelBuilder.Entity("EventService.Infrastructure.Persistence.EventEntity", b =>
        {
            b.Navigation("Zones");
        });
    }
}
