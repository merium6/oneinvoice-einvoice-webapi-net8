using Application.Abstractions.ThirdParty.LhdnService.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService.Helpers;
public class InvoiceMapper
{
    public InvoiceXmlDto MapToInvoiceXmlDto(InvoiceRequestDto request)
    {
        // Map the header elements.
        var invoiceXmlDto = new InvoiceXmlDto
        {
            InVoiceNumber = new ID
            {
                text = request.InvoiceNumber
            },
            IssueDate = request.IssueDate.ToString("yyyy-MM-dd"),
            IssueTime = request.IssueTime.ToString(@"hh\:mm\:ss") + "Z",
            InvoiceTypeCode = new InvoiceTypeCode
            {
                listVersionID = "1.0",
                //listVersionID = request.InvoiceTypeCodeListVersionId,
                text = request.InvoiceTypeCodeValue
            },
            DocumentCurrencyCode = request.CurrencyCode,
            TaxCurrencyCode = request.CurrencyCode,
            InvoicePeriod = new InvoicePeriod
            {
                StartDate = request.BillingPeriodStart.ToString("yyyy-MM-dd"),
                EndDate = request.BillingPeriodEnd.ToString("yyyy-MM-dd"),
                Description = $"Billing period from {request.BillingPeriodStart:yyyy-MM-dd} to {request.BillingPeriodEnd:yyyy-MM-dd}"
            },
            BillingReference = new BillingReference
            {
                AdditionalDocumentReference = new AdditionalDocumentReference
                {
                    AdditionalDocumentReferenceID =new ID { text = request.BillReferenceNumber },
                    //DocumentType = "Invoice", // Adjust as needed
                    DocumentDescription = "Billing Reference"
                }
            },
            // You can add AdditionalDocumentReference items if needed:
            AdditionalDocumentReference = new List<AdditionalDocumentReference>(),

            // Map supplier (seller) details.
            AccountingSupplierParty = new AccountingSupplierParty
            {
                AdditionalAccountID = new AdditionalAccountID
                {
                    schemeAgencyName = "", // Hardcoded or from request eg CertEX
                    text = ""   // eg PO#PO15492
                },
                
                Party = new Party
                {
                    IndustryClassificationCode = new IndustryClassificationCode
                    { 
                        name =request.SupplierMiscName,
                        text =request.SupplierMISCCode,
                    },
                    PartyIdentification = new List<PartyIdentification>
                    {
                        new PartyIdentification
                        {
                            PartyidentifyID  = new ID
                            {
                                schemeID = "TIN",
                                text = request.SupplierTIN,
                            }
                        },
                        new PartyIdentification
                        {
                            PartyidentifyID  = new ID
                            {
                                schemeID = "BRN",
                                text = request.SupplierIdentificationNumber,
                            }
                        }
                    },
                    PostalAddress = new PostalAddress
                    {
                        CityName = request.SupplierCityName,
                        PostalZone = request.SupplierPostalZone,
                        CountrySubentityCode = request.SupplierStateId,
                        AddressLine = new List<AddressLine>
                        {
                            new AddressLine { Line = request.SupplierAddress }
                        },
                        Country = new Country
                        {
                            IdentificationCode = new IdentificationCode
                            {
                                listID = "ISO3166-1",
                                listAgencyID = 6,
                                text = request.SupplierCountryId.ToString()
                            }
                        }
                    },
                    PartyLegalEntity = new PartyLegalEntity
                    {
                        RegistrationName = request.SupplierName
                    },
                    Contact = new Contact
                    {
                        Telephone = request.SupplierContactNumber,
                        ElectronicMail = request.SupplierEmail
                    }
                }
            },

            // Map buyer (customer) details.
            AccountingCustomerParty = new AccountingCustomerParty
            {
                Party = new Party
                {
                    PartyIdentification = new List<PartyIdentification>
                    {
                        new PartyIdentification
                        {
                            PartyidentifyID  = new ID
                            {
                                schemeID = "TIN",
                                text = request.BuyerTin,
                            }
                        },
                        new PartyIdentification
                        {
                            PartyidentifyID  = new ID
                            {
                                schemeID = request.IDType,
                                text = request.BuyerIdentificationNumber,
                            }
                        }
                    },
                    PostalAddress = new PostalAddress
                    {
                        CityName = request.BuyerCityName,
                        PostalZone = request.BuyerPostalZone,
                        CountrySubentityCode = request.BuyerStateId,
                        AddressLine = new List<AddressLine>
                        {
                            new AddressLine { Line = request.BuyerAddress1 }
                        },
                        Country = new Country
                        {
                            IdentificationCode = new IdentificationCode
                            {
                                listID = "ISO-4217",
                                listAgencyID = 6,
                                text = request.BuyerCountryId.ToString()
                            }
                        }
                    },
                    PartyLegalEntity = new PartyLegalEntity
                    {
                        RegistrationName = request.BuyerName
                    },
                    Contact = new Contact
                    {
                        Telephone = request.BuyerContactNumber,
                        ElectronicMail = request.BuyerEmail
                    }
                }
            },

            // Optionally map the delivery (shipping) details.
            Delivery = new Delivery
            {
                DeliveryParty = new DeliveryParty
                {
                    PartyIdentification = new List<PartyIdentification>
                    {
                        new PartyIdentification
                        {
                            PartyidentifyID  = new ID
                            {
                                schemeID = "ShippingID",
                                text = request.ShippingRecipientTIN,
                            }
                        }
                    },
                    PostalAddress = new PostalAddress
                    {
                        CityName = request.ShippingRecipientCityName,
                        PostalZone = request.ShippingRecipientPostalZone,
                        CountrySubentityCode = request.ShippingRecipientStateId ?? "",
                        AddressLine = new List<AddressLine>
                        {
                            new AddressLine { Line = request.ShippingRecipientAddress1 }
                        },
                        Country = new Country
                        {
                            IdentificationCode = new IdentificationCode
                            {
                                listID = "ISO",
                                listAgencyID = 1,
                                text = (request.ShippingRecipientCountryId ?? "").ToString()
                            }
                        }
                    },
                    PartyLegalEntity = new PartyLegalEntity
                    {
                        RegistrationName = request.ShippingRecipientName
                    }
                },
                // For simplicity, a default shipment is created. Adjust as needed.
                Shipment = new Shipment
                {
                    ID = new ID { text = "1" },
                    FreightAllowanceCharge = new FreightAllowanceCharge
                    {
                        ChargeIndicator = false,
                        AllowanceChargeReason = "Standard",
                        Amount = new Amount
                        {
                            currencyID = request.CurrencyCode,
                            text = 0
                        }
                    }
                }
            },

            // Map payment details.
            PaymentMeans = new PaymentMeans
            {
                PaymentMeansCode = request.PaymentModeId,
                PayeeFinancialAccount = new PayeeFinancialAccount
                {
                    // Assuming the bank account is numeric. Convert if necessary.
                    ID = new ID
                    {
                        text = request.SupplierBankAccount
                        },
                }
            },
            PaymentTerms = new PaymentTerms
            {
                Note = request.PaymentTerms
            },
            PrepaidPayment = new PrepaidPayment
            {
                ID = new ID
                {
                    text = request.PrePaymentReference
                },
                PaidAmount = new PaidAmount
                {
                    currencyID = request.CurrencyCode,
                    text = request.PrePaymentAmount
                },
                PaidDate = request.PrePaymentDate.ToString("yyyy-MM-dd"),
                PaidTime = request.PrePaymentTime.ToString(@"hh\:mm\:ss") + "Z"
            },

            // Map Tax and Monetary totals.
            TaxTotal = new TaxTotal
            {
                TaxAmount = new TaxAmount
                {
                    currencyID = request.CurrencyCode,
                    text = request.TotalTaxAmount
                },
                TaxSubtotal = new TaxSubtotal
                {
                    TaxableAmount = new TaxableAmount
                    {
                        currencyID = request.CurrencyCode,
                        text = request.TotalTaxableAmount
                    },
                    TaxAmount = new TaxAmount
                    {
                        currencyID = request.CurrencyCode,
                        text = request.TotalTaxAmount
                    },
                    TaxCategory = new TaxCategory
                    {
                        ID = new ID
                        {
                            text = request.TaxTypeId.ToString()
                        },
                        //Percent = request.TaxRate,
                        //TaxExemptionReason = request.TaxExemptionDetails,
                        TaxScheme = new TaxScheme
                        {
                            TaxSchemeID = new ID
                            {
                                schemeID = "TaxScheme",
                                text = request.TaxTypeId.ToString(),
                                schemeAgencyID = 1
                            }
                        }
                    }
                }
            },
            LegalMonetaryTotal = new LegalMonetaryTotal
            {
                LineExtensionAmount = new LineExtensionAmount
                {
                    currencyID = request.CurrencyCode,
                    text = request.TotalExcludingTax
                },
                TaxExclusiveAmount = new TaxExclusiveAmount
                {
                    currencyID = request.CurrencyCode,
                    text = request.TotalExcludingTax
                },
                TaxInclusiveAmount = new TaxInclusiveAmount
                {
                    currencyID = request.CurrencyCode,
                    text = request.TotalIncludingTax
                },
                AllowanceTotalAmount = new AllowanceTotalAmount
                {
                    currencyID = request.CurrencyCode,
                    text = request.InvoiceAdditionalDiscountAmount
                },
                ChargeTotalAmount = new ChargeTotalAmount
                {
                    currencyID = request.CurrencyCode,
                    text = request.InvoiceAdditionalFeeAmount
                },
                PayableRoundingAmount = new PayableRoundingAmount
                {
                    currencyID = request.CurrencyCode,
                    text = request.RoundingAmount
                },
                PayableAmount = new PayableAmount
                {
                    currencyID = request.CurrencyCode,
                    text = request.TotalPayableAmount
                }
            },

            // Map an invoice line. If there are multiple lines, you might iterate over them.
            InvoiceLine = MapInvoiceLine(request.InvoiceLineItems.FirstOrDefault()),

            // Set the XML namespace attributes.
            xmlns = "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2",
            //cac = "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2",
            //cbc = "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2",
            text = string.Empty
        };

        return invoiceXmlDto;
    }

    private InvoiceLine MapInvoiceLine(InvoiceLineItemsDto item)
    {
        if (item == null)
            return null;

        return new InvoiceLine
        {
            ID = new ID
            {
                text = item.LineNumber.ToString()
            },
            InvoicedQuantity = new InvoicedQuantity
            {
                unitCode = item.UnitMeasurement,
                text = item.Quantity
            },
            LineExtensionAmount = new LineExtensionAmount
            {
                currencyID = item.CurrencyCode,
                text = item.Subtotal
            },
            // Map any discount as an AllowanceCharge if present.
            AllowanceCharge = item.DiscountAmount > 0 ? new List<AllowanceCharge>
            {
                new AllowanceCharge
                {
                    ChargeIndicator = false,
                    AllowanceChargeReason = "Discount",
                    Amount = new Amount
                    {
                        currencyID = item.CurrencyCode,
                        text = (int)item.DiscountAmount
                    }
                    //MultiplierFactorNumeric = item.DiscountRate
                }
            } : null,
            TaxTotal = new TaxTotal
            {
                TaxAmount = new TaxAmount
                {
                    currencyID = item.CurrencyCode,
                    text = item.TaxAmount
                },
                TaxSubtotal = new TaxSubtotal
                {
                    TaxableAmount = new TaxableAmount
                    {
                        currencyID = item.CurrencyCode,
                        text = item.TotalExcludingTax
                    },
                    TaxAmount = new TaxAmount
                    {
                        currencyID = item.CurrencyCode,
                        text = item.TaxAmount
                    },
                    TaxCategory = new TaxCategory
                    {
                        ID = new ID
                        {
                            text = item.TaxTypeId.ToString()
                        },
                        //Percent = item.TaxRate,
                        //TaxExemptionReason = item.TaxExemptionDetails,
                        //TaxExemptionReason = "Exempt New Means of Transport",
                        TaxScheme = new TaxScheme
                        {
                            TaxSchemeID = new ID
                            {
                                schemeID = "TaxScheme",
                                text = item.TaxTypeId.ToString(),
                                schemeAgencyID = 1
                            }
                        }
                    }
                }
            },
            Item = new Item
            {
                Description = item.Description,
                OriginCountry = new OriginCountry
                {
                    IdentificationCode = item.CountryId.ToString()
                },
                CommodityClassification = new List<CommodityClassification>
                {
                    new CommodityClassification
                    {
                        ItemClassificationCode = new ItemClassificationCode
                        {
                            listID = "CLASS",
                            text = item.ClassificationCodeId
                        }
                    }
                }
            },
            Price = new Price
            {
                PriceAmount = new PriceAmount
                {
                    currencyID = item.CurrencyCode,
                    text = (int)item.UnitPrice
                }
            },
            ItemPriceExtension = new ItemPriceExtension
            {
                Amount = new Amount
                {
                    currencyID = item.CurrencyCode,
                    text = (int)item.UnitPrice
                }
            }
        };
    }
}
