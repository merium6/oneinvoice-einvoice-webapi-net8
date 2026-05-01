using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class invoiceresponse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoice_Addresses_ShippingRecipientAddressId",
                table: "Invoice");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoice_Buyers_BuyerId",
                table: "Invoice");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoice_Companies_SupplierId",
                table: "Invoice");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoice_CurrencyCodes_CurrencyCodeId",
                table: "Invoice");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoice_EInvoiceTypes_InvoiceTypeCodeId",
                table: "Invoice");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoice_PaymentModes_PaymentModeId",
                table: "Invoice");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoice_TaxTypes_TaxTypeId",
                table: "Invoice");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceLineItem_ClassificationCodes_ClassificationCodeId",
                table: "InvoiceLineItem");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceLineItem_Countries_CountryId",
                table: "InvoiceLineItem");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceLineItem_CurrencyCodes_CurrencyCodeId",
                table: "InvoiceLineItem");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceLineItem_Invoice_InvoiceId",
                table: "InvoiceLineItem");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceLineItem_Invoice_InvoiceId1",
                table: "InvoiceLineItem");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceLineItem_TaxTypes_TaxTypeId",
                table: "InvoiceLineItem");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceLineItem_UnitMeasurements_UnitMeasurementId",
                table: "InvoiceLineItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_InvoiceLineItem",
                table: "InvoiceLineItem");

            migrationBuilder.DropIndex(
                name: "IX_InvoiceLineItem_InvoiceId1",
                table: "InvoiceLineItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Invoice",
                table: "Invoice");

            migrationBuilder.DropIndex(
                name: "IX_Invoice_CurrencyCodeId",
                table: "Invoice");

            migrationBuilder.DropIndex(
                name: "IX_Invoice_InvoiceTypeCodeId",
                table: "Invoice");

            migrationBuilder.DropIndex(
                name: "IX_Invoice_ShippingRecipientAddressId",
                table: "Invoice");

            migrationBuilder.DropColumn(
                name: "InvoiceId1",
                table: "InvoiceLineItem");

            migrationBuilder.DropColumn(
                name: "CurrencyCodeId",
                table: "Invoice");

            migrationBuilder.EnsureSchema(
                name: "GeneralSettings");

            migrationBuilder.EnsureSchema(
                name: "InvoiceResponse");

            migrationBuilder.EnsureSchema(
                name: "Invoice");

            migrationBuilder.EnsureSchema(
                name: "invoiceresponse");

            migrationBuilder.RenameTable(
                name: "UnitMeasurements",
                newName: "UnitMeasurements",
                newSchema: "GeneralSettings");

            migrationBuilder.RenameTable(
                name: "TaxTypes",
                newName: "TaxTypes",
                newSchema: "GeneralSettings");

            migrationBuilder.RenameTable(
                name: "States",
                newName: "States",
                newSchema: "GeneralSettings");

            migrationBuilder.RenameTable(
                name: "PaymentModes",
                newName: "PaymentModes",
                newSchema: "GeneralSettings");

            migrationBuilder.RenameTable(
                name: "EInvoiceTypes",
                newName: "EInvoiceTypes",
                newSchema: "GeneralSettings");

            migrationBuilder.RenameTable(
                name: "CurrencyCodes",
                newName: "CurrencyCodes",
                newSchema: "GeneralSettings");

            migrationBuilder.RenameTable(
                name: "Countries",
                newName: "Countries",
                newSchema: "GeneralSettings");

            migrationBuilder.RenameTable(
                name: "ClassificationCodes",
                newName: "ClassificationCodes",
                newSchema: "GeneralSettings");

            migrationBuilder.RenameTable(
                name: "InvoiceLineItem",
                newName: "InvoiceLineItems",
                newSchema: "Invoice");

            migrationBuilder.RenameTable(
                name: "Invoice",
                newName: "Invoices",
                newSchema: "Invoice");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceLineItem_UnitMeasurementId",
                schema: "Invoice",
                table: "InvoiceLineItems",
                newName: "IX_InvoiceLineItems_UnitMeasurementId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceLineItem_TaxTypeId",
                schema: "Invoice",
                table: "InvoiceLineItems",
                newName: "IX_InvoiceLineItems_TaxTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceLineItem_InvoiceId",
                schema: "Invoice",
                table: "InvoiceLineItems",
                newName: "IX_InvoiceLineItems_InvoiceId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceLineItem_CurrencyCodeId",
                schema: "Invoice",
                table: "InvoiceLineItems",
                newName: "IX_InvoiceLineItems_CurrencyCodeId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceLineItem_CountryId",
                schema: "Invoice",
                table: "InvoiceLineItems",
                newName: "IX_InvoiceLineItems_CountryId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceLineItem_ClassificationCodeId",
                schema: "Invoice",
                table: "InvoiceLineItems",
                newName: "IX_InvoiceLineItems_ClassificationCodeId");

            migrationBuilder.RenameIndex(
                name: "IX_Invoice_TaxTypeId",
                schema: "Invoice",
                table: "Invoices",
                newName: "IX_Invoices_TaxTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_Invoice_SupplierId",
                schema: "Invoice",
                table: "Invoices",
                newName: "IX_Invoices_SupplierId");

            migrationBuilder.RenameIndex(
                name: "IX_Invoice_PaymentModeId",
                schema: "Invoice",
                table: "Invoices",
                newName: "IX_Invoices_PaymentModeId");

            migrationBuilder.RenameIndex(
                name: "IX_Invoice_BuyerId",
                schema: "Invoice",
                table: "Invoices",
                newName: "IX_Invoices_BuyerId");

            migrationBuilder.AddColumn<int>(
                name: "EInvoiceTypeId",
                schema: "Invoice",
                table: "Invoices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ShippingAddressId",
                schema: "Invoice",
                table: "Invoices",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_InvoiceLineItems",
                schema: "Invoice",
                table: "InvoiceLineItems",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Invoices",
                schema: "Invoice",
                table: "Invoices",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "DocumentSubmissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubmissionUID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubmissionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocumentCount = table.Column<int>(type: "int", nullable: false),
                    DateTimeReceived = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateTimeValidated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InvoiceId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentSubmissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DocumentSubmissions_Invoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalSchema: "Invoice",
                        principalTable: "Invoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InvoiceResponseErrors",
                schema: "InvoiceResponse",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    PropertyPath = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    ErrorCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ErrorMessage = table.Column<string>(type: "TEXT", nullable: false),
                    ErrorMessageMS = table.Column<string>(type: "TEXT", nullable: true),
                    Target = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    ParentErrorId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvoiceResponseErrors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvoiceResponseErrors_InvoiceResponseErrors_ParentErrorId",
                        column: x => x.ParentErrorId,
                        principalSchema: "InvoiceResponse",
                        principalTable: "InvoiceResponseErrors",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AcceptedDocument",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubmissionId = table.Column<int>(type: "int", nullable: false),
                    Uuid = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InvoiceCodeNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateTimeIssued = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateTimeReceived = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocumentSubmissionId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcceptedDocument", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AcceptedDocument_DocumentSubmissions_DocumentSubmissionId",
                        column: x => x.DocumentSubmissionId,
                        principalTable: "DocumentSubmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DocumentDetails",
                schema: "InvoiceResponse",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Uuid = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SubmissionUID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    InternalId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TypeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TypeVersionName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IssuerTin = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IssuerName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ReceiverId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ReceiverName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    DateTimeIssued = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateTimeReceived = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateTimeValidated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TotalExcludingTax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalNetAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPayableAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CancelDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RejectRequestDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DocumentStatusReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DocumentSubmissionId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DocumentDetails_DocumentSubmissions_DocumentSubmissionId",
                        column: x => x.DocumentSubmissionId,
                        principalTable: "DocumentSubmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RejectedDocuments",
                schema: "invoiceresponse",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubmissionId = table.Column<int>(type: "int", nullable: false),
                    InvoiceCodeNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DateTimeReceived = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateTimeRejected = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DocumentSubmissionId = table.Column<int>(type: "int", nullable: false),
                    ErrorId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RejectedDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RejectedDocuments_DocumentSubmissions_DocumentSubmissionId",
                        column: x => x.DocumentSubmissionId,
                        principalTable: "DocumentSubmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RejectedDocuments_InvoiceResponseErrors_ErrorId",
                        column: x => x.ErrorId,
                        principalSchema: "InvoiceResponse",
                        principalTable: "InvoiceResponseErrors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "DocumentValidationResults",
                schema: "InvoiceResponse",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentDetailId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentValidationResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DocumentValidationResults_DocumentDetails_DocumentDetailId",
                        column: x => x.DocumentDetailId,
                        principalSchema: "InvoiceResponse",
                        principalTable: "DocumentDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ValidationStepResults",
                schema: "InvoiceResponse",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ErrorId = table.Column<int>(type: "int", nullable: true),
                    DocumentValidationResultId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ValidationStepResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ValidationStepResults_DocumentValidationResults_DocumentValidationResultId",
                        column: x => x.DocumentValidationResultId,
                        principalSchema: "InvoiceResponse",
                        principalTable: "DocumentValidationResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ValidationStepResults_InvoiceResponseErrors_ErrorId",
                        column: x => x.ErrorId,
                        principalSchema: "InvoiceResponse",
                        principalTable: "InvoiceResponseErrors",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_EInvoiceTypeId",
                schema: "Invoice",
                table: "Invoices",
                column: "EInvoiceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_ShippingAddressId",
                schema: "Invoice",
                table: "Invoices",
                column: "ShippingAddressId");

            migrationBuilder.CreateIndex(
                name: "IX_AcceptedDocument_DocumentSubmissionId",
                table: "AcceptedDocument",
                column: "DocumentSubmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentDetails_DocumentSubmissionId",
                schema: "InvoiceResponse",
                table: "DocumentDetails",
                column: "DocumentSubmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentSubmissions_InvoiceId",
                table: "DocumentSubmissions",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentValidationResults_DocumentDetailId",
                schema: "InvoiceResponse",
                table: "DocumentValidationResults",
                column: "DocumentDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceResponseErrors_ParentErrorId",
                schema: "InvoiceResponse",
                table: "InvoiceResponseErrors",
                column: "ParentErrorId");

            migrationBuilder.CreateIndex(
                name: "IX_RejectedDocuments_DocumentSubmissionId",
                schema: "invoiceresponse",
                table: "RejectedDocuments",
                column: "DocumentSubmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_RejectedDocuments_ErrorId",
                schema: "invoiceresponse",
                table: "RejectedDocuments",
                column: "ErrorId");

            migrationBuilder.CreateIndex(
                name: "IX_ValidationStepResults_DocumentValidationResultId",
                schema: "InvoiceResponse",
                table: "ValidationStepResults",
                column: "DocumentValidationResultId");

            migrationBuilder.CreateIndex(
                name: "IX_ValidationStepResults_ErrorId",
                schema: "InvoiceResponse",
                table: "ValidationStepResults",
                column: "ErrorId");

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceLineItems_ClassificationCodes_ClassificationCodeId",
                schema: "Invoice",
                table: "InvoiceLineItems",
                column: "ClassificationCodeId",
                principalSchema: "GeneralSettings",
                principalTable: "ClassificationCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceLineItems_Countries_CountryId",
                schema: "Invoice",
                table: "InvoiceLineItems",
                column: "CountryId",
                principalSchema: "GeneralSettings",
                principalTable: "Countries",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceLineItems_CurrencyCodes_CurrencyCodeId",
                schema: "Invoice",
                table: "InvoiceLineItems",
                column: "CurrencyCodeId",
                principalSchema: "GeneralSettings",
                principalTable: "CurrencyCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceLineItems_Invoices_InvoiceId",
                schema: "Invoice",
                table: "InvoiceLineItems",
                column: "InvoiceId",
                principalSchema: "Invoice",
                principalTable: "Invoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceLineItems_TaxTypes_TaxTypeId",
                schema: "Invoice",
                table: "InvoiceLineItems",
                column: "TaxTypeId",
                principalSchema: "GeneralSettings",
                principalTable: "TaxTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceLineItems_UnitMeasurements_UnitMeasurementId",
                schema: "Invoice",
                table: "InvoiceLineItems",
                column: "UnitMeasurementId",
                principalSchema: "GeneralSettings",
                principalTable: "UnitMeasurements",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Addresses_ShippingAddressId",
                schema: "Invoice",
                table: "Invoices",
                column: "ShippingAddressId",
                principalTable: "Addresses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Buyers_BuyerId",
                schema: "Invoice",
                table: "Invoices",
                column: "BuyerId",
                principalTable: "Buyers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Companies_SupplierId",
                schema: "Invoice",
                table: "Invoices",
                column: "SupplierId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_EInvoiceTypes_EInvoiceTypeId",
                schema: "Invoice",
                table: "Invoices",
                column: "EInvoiceTypeId",
                principalSchema: "GeneralSettings",
                principalTable: "EInvoiceTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_PaymentModes_PaymentModeId",
                schema: "Invoice",
                table: "Invoices",
                column: "PaymentModeId",
                principalSchema: "GeneralSettings",
                principalTable: "PaymentModes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_TaxTypes_TaxTypeId",
                schema: "Invoice",
                table: "Invoices",
                column: "TaxTypeId",
                principalSchema: "GeneralSettings",
                principalTable: "TaxTypes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceLineItems_ClassificationCodes_ClassificationCodeId",
                schema: "Invoice",
                table: "InvoiceLineItems");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceLineItems_Countries_CountryId",
                schema: "Invoice",
                table: "InvoiceLineItems");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceLineItems_CurrencyCodes_CurrencyCodeId",
                schema: "Invoice",
                table: "InvoiceLineItems");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceLineItems_Invoices_InvoiceId",
                schema: "Invoice",
                table: "InvoiceLineItems");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceLineItems_TaxTypes_TaxTypeId",
                schema: "Invoice",
                table: "InvoiceLineItems");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceLineItems_UnitMeasurements_UnitMeasurementId",
                schema: "Invoice",
                table: "InvoiceLineItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Addresses_ShippingAddressId",
                schema: "Invoice",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Buyers_BuyerId",
                schema: "Invoice",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Companies_SupplierId",
                schema: "Invoice",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_EInvoiceTypes_EInvoiceTypeId",
                schema: "Invoice",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_PaymentModes_PaymentModeId",
                schema: "Invoice",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_TaxTypes_TaxTypeId",
                schema: "Invoice",
                table: "Invoices");

            migrationBuilder.DropTable(
                name: "AcceptedDocument");

            migrationBuilder.DropTable(
                name: "RejectedDocuments",
                schema: "invoiceresponse");

            migrationBuilder.DropTable(
                name: "ValidationStepResults",
                schema: "InvoiceResponse");

            migrationBuilder.DropTable(
                name: "DocumentValidationResults",
                schema: "InvoiceResponse");

            migrationBuilder.DropTable(
                name: "InvoiceResponseErrors",
                schema: "InvoiceResponse");

            migrationBuilder.DropTable(
                name: "DocumentDetails",
                schema: "InvoiceResponse");

            migrationBuilder.DropTable(
                name: "DocumentSubmissions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Invoices",
                schema: "Invoice",
                table: "Invoices");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_EInvoiceTypeId",
                schema: "Invoice",
                table: "Invoices");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_ShippingAddressId",
                schema: "Invoice",
                table: "Invoices");

            migrationBuilder.DropPrimaryKey(
                name: "PK_InvoiceLineItems",
                schema: "Invoice",
                table: "InvoiceLineItems");

            migrationBuilder.DropColumn(
                name: "EInvoiceTypeId",
                schema: "Invoice",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "ShippingAddressId",
                schema: "Invoice",
                table: "Invoices");

            migrationBuilder.RenameTable(
                name: "UnitMeasurements",
                schema: "GeneralSettings",
                newName: "UnitMeasurements");

            migrationBuilder.RenameTable(
                name: "TaxTypes",
                schema: "GeneralSettings",
                newName: "TaxTypes");

            migrationBuilder.RenameTable(
                name: "States",
                schema: "GeneralSettings",
                newName: "States");

            migrationBuilder.RenameTable(
                name: "PaymentModes",
                schema: "GeneralSettings",
                newName: "PaymentModes");

            migrationBuilder.RenameTable(
                name: "EInvoiceTypes",
                schema: "GeneralSettings",
                newName: "EInvoiceTypes");

            migrationBuilder.RenameTable(
                name: "CurrencyCodes",
                schema: "GeneralSettings",
                newName: "CurrencyCodes");

            migrationBuilder.RenameTable(
                name: "Countries",
                schema: "GeneralSettings",
                newName: "Countries");

            migrationBuilder.RenameTable(
                name: "ClassificationCodes",
                schema: "GeneralSettings",
                newName: "ClassificationCodes");

            migrationBuilder.RenameTable(
                name: "Invoices",
                schema: "Invoice",
                newName: "Invoice");

            migrationBuilder.RenameTable(
                name: "InvoiceLineItems",
                schema: "Invoice",
                newName: "InvoiceLineItem");

            migrationBuilder.RenameIndex(
                name: "IX_Invoices_TaxTypeId",
                table: "Invoice",
                newName: "IX_Invoice_TaxTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_Invoices_SupplierId",
                table: "Invoice",
                newName: "IX_Invoice_SupplierId");

            migrationBuilder.RenameIndex(
                name: "IX_Invoices_PaymentModeId",
                table: "Invoice",
                newName: "IX_Invoice_PaymentModeId");

            migrationBuilder.RenameIndex(
                name: "IX_Invoices_BuyerId",
                table: "Invoice",
                newName: "IX_Invoice_BuyerId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceLineItems_UnitMeasurementId",
                table: "InvoiceLineItem",
                newName: "IX_InvoiceLineItem_UnitMeasurementId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceLineItems_TaxTypeId",
                table: "InvoiceLineItem",
                newName: "IX_InvoiceLineItem_TaxTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceLineItems_InvoiceId",
                table: "InvoiceLineItem",
                newName: "IX_InvoiceLineItem_InvoiceId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceLineItems_CurrencyCodeId",
                table: "InvoiceLineItem",
                newName: "IX_InvoiceLineItem_CurrencyCodeId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceLineItems_CountryId",
                table: "InvoiceLineItem",
                newName: "IX_InvoiceLineItem_CountryId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceLineItems_ClassificationCodeId",
                table: "InvoiceLineItem",
                newName: "IX_InvoiceLineItem_ClassificationCodeId");

            migrationBuilder.AddColumn<int>(
                name: "CurrencyCodeId",
                table: "Invoice",
                type: "int",
                maxLength: 3,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InvoiceId1",
                table: "InvoiceLineItem",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Invoice",
                table: "Invoice",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_InvoiceLineItem",
                table: "InvoiceLineItem",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_CurrencyCodeId",
                table: "Invoice",
                column: "CurrencyCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_InvoiceTypeCodeId",
                table: "Invoice",
                column: "InvoiceTypeCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_ShippingRecipientAddressId",
                table: "Invoice",
                column: "ShippingRecipientAddressId");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceLineItem_InvoiceId1",
                table: "InvoiceLineItem",
                column: "InvoiceId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoice_Addresses_ShippingRecipientAddressId",
                table: "Invoice",
                column: "ShippingRecipientAddressId",
                principalTable: "Addresses",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoice_Buyers_BuyerId",
                table: "Invoice",
                column: "BuyerId",
                principalTable: "Buyers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoice_Companies_SupplierId",
                table: "Invoice",
                column: "SupplierId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoice_CurrencyCodes_CurrencyCodeId",
                table: "Invoice",
                column: "CurrencyCodeId",
                principalTable: "CurrencyCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoice_EInvoiceTypes_InvoiceTypeCodeId",
                table: "Invoice",
                column: "InvoiceTypeCodeId",
                principalTable: "EInvoiceTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoice_PaymentModes_PaymentModeId",
                table: "Invoice",
                column: "PaymentModeId",
                principalTable: "PaymentModes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoice_TaxTypes_TaxTypeId",
                table: "Invoice",
                column: "TaxTypeId",
                principalTable: "TaxTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceLineItem_ClassificationCodes_ClassificationCodeId",
                table: "InvoiceLineItem",
                column: "ClassificationCodeId",
                principalTable: "ClassificationCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceLineItem_Countries_CountryId",
                table: "InvoiceLineItem",
                column: "CountryId",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceLineItem_CurrencyCodes_CurrencyCodeId",
                table: "InvoiceLineItem",
                column: "CurrencyCodeId",
                principalTable: "CurrencyCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceLineItem_Invoice_InvoiceId",
                table: "InvoiceLineItem",
                column: "InvoiceId",
                principalTable: "Invoice",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceLineItem_Invoice_InvoiceId1",
                table: "InvoiceLineItem",
                column: "InvoiceId1",
                principalTable: "Invoice",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceLineItem_TaxTypes_TaxTypeId",
                table: "InvoiceLineItem",
                column: "TaxTypeId",
                principalTable: "TaxTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceLineItem_UnitMeasurements_UnitMeasurementId",
                table: "InvoiceLineItem",
                column: "UnitMeasurementId",
                principalTable: "UnitMeasurements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
