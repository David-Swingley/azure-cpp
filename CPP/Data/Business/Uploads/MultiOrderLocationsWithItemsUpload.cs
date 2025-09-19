using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

using CPP.Data.Business.Items;
using CPP.Data.Business.NetSuite;
using CPP.Data.Business.Validation;

using Microsoft.Extensions.DependencyInjection;

namespace CPP.Data.Business.Uploads
{
    public class MultiOrderLocationsWithItemsUpload : NetSuiteOrderExport, IValidatableObject
    {
        [Required]
        [ShipMethodValidation]
        public override string ShipMethod { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Items is { Count: > 0 })
            {
                var multiOrderItemRepo = validationContext.GetRequiredService<MultiOrderItemRepo>();
                List<Item> multiOrderItems = multiOrderItemRepo.List();

                foreach (KeyValuePair<int, NetSuiteOrderItemExport> kvp in Items)
                {
                    NetSuiteOrderItemExport item = kvp.Value;

                    Item multiOrderItem = multiOrderItems.FirstOrDefault(i =>
                        string.Equals(i.Name, item.Item, StringComparison.OrdinalIgnoreCase));
                    if (multiOrderItem == null)
                    {
                        yield return new ValidationResult(
                            $"Incorrect Item{kvp.Key} value",
                            new[] { nameof(Items) });
                    }
                }
            }
        }
    }
}