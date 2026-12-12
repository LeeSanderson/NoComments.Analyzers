// Copyright (c) 2026 Example Shop. Licensed under the MIT License.

using System.Text.RegularExpressions;

namespace Shop.Core;

/// <summary>
/// Stores orders.
/// </summary>
public sealed class OrderRepository
{
    private readonly List<Order> _orders = [];

    // We deliberately keep orders in a plain list rather than using EF Core:
    // bulk imports of 50k orders took minutes through EF's change tracker.
    // Moving to EF means re-benchmarking the nightly import first.
    private IReadOnlyList<Order> Orders => _orders;

    /// <summary>
    /// Saves an order.
    /// </summary>
    /// <param name="order">The order to save.</param>
    public void Save(Order order)
    {
        // TODO: add logging
        _orders.Add(order);
    }

    /// <summary>
    /// Finds the orders that ship to a country.
    /// </summary>
    /// <param name="country">The country code.</param>
    /// <returns>The matching orders.</returns>
    public IEnumerable<Order> ShippingTo(string country)
    {
        // TODO: add logging
        // language=regex
        const string countryCode = "^[A-Z]{2}$";
        if (!Regex.IsMatch(country, countryCode))
        {
            throw new ArgumentException("Expected a two-letter country code.", nameof(country));
        }

        return Orders.Where(o => o.Country == country);
    }

    /// <summary>
    /// Saves several orders.
    /// </summary>
    /// <param name="orders">The orders to save.</param>
    /// <returns>The number of orders saved.</returns>
    public int SaveAll(IEnumerable<Order> orders)
    {
        _orders.AddRange(orders);
        // ReSharper disable once PossibleMultipleEnumeration
        return orders.Count();
    }

    /* Orders are never deleted: finance needs the full history for audits.
       Keep an append-only store even if the storage technology changes. */
    /// <summary>
    /// Counts the stored orders.
    /// </summary>
    /// <returns>The number of orders.</returns>
    public int Count() => _orders.Count;
}
