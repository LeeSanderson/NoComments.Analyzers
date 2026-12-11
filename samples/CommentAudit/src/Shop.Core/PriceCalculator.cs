// Copyright (c) 2026 Example Shop. Licensed under the MIT License.

namespace Shop.Core;

/// <summary>
/// Calculates the price a customer pays for an order.
/// </summary>
public sealed class PriceCalculator
{
    /// <summary>
    /// Returns the gross total of the order.
    /// </summary>
    /// <param name="order">The order to price.</param>
    /// <returns>The total including tax.</returns>
    public decimal Total(Order order)
    {
        // Add 20% VAT to orders shipped to the UK
        var gross = order.Country == "GB" ? order.Net * 1.2m : order.Net;

        // var discount = order.Net * 0.1m;
        // gross -= discount;

        // HACK: round twice because the payment gateway truncates to 2dp and we got
        // penny differences in reconciliation. Remove when the gateway v2 API ships.
        gross = Math.Round(Math.Round(gross, 3), 2);

        // return the total
        return gross;
    }
}
