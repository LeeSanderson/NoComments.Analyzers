// Copyright (c) 2026 Example Shop. Licensed under the MIT License.

namespace Shop.Core;

/// <summary>
/// An order placed by a customer.
/// </summary>
/// <param name="Country">The ISO 3166-1 alpha-2 code of the country the order ships to.</param>
/// <param name="Net">The order total before tax.</param>
public sealed record Order(string Country, decimal Net);
