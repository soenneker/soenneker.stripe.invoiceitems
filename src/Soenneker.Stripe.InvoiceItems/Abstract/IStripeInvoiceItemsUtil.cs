using System;
using System.Threading;
using System.Threading.Tasks;
using Soenneker.Stripe.OpenApiClient.Models;
using Soenneker.Stripe.Client;

namespace Soenneker.Stripe.InvoiceItems.Abstract;

/// <summary>
/// Creates, retrieves, updates, lists, and deletes Stripe invoice items.
/// </summary>
public interface IStripeInvoiceItemsUtil : IDisposable, IAsyncDisposable
{
    /// <summary>
    /// Releases the lazily initialized invoice-item service owned by this utility.
    /// </summary>
    new void Dispose();

    /// <summary>
    /// Asynchronously releases the lazily initialized invoice-item service owned by this utility.
    /// </summary>
    new ValueTask DisposeAsync();

    /// <summary>
    /// Creates a new <see cref="Invoiceitem"/> in Stripe.
    /// </summary>
    /// <param name="options">
    /// The <see cref="PostInvoiceitemsXWwwFormUrlencodedRequest"/> to use when creating the invoice item.
    /// </param>
    /// <param name="requestOptions">
    /// Optional <see cref="StripeRequestOptions"/> to control the Stripe API request.
    /// </param>
    /// <param name="cancellationToken">
    /// A <see cref="CancellationToken"/> to cancel the operation.
    /// </param>
    /// <returns>
    /// The newly created <see cref="Invoiceitem"/>.
    /// </returns>
    ValueTask<Invoiceitem> Create(PostInvoiceitemsXWwwFormUrlencodedRequest options, StripeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves an existing <see cref="Invoiceitem"/> by its identifier.
    /// </summary>
    /// <param name="invoiceItemId">
    /// The identifier of the invoice item to retrieve.
    /// </param>
    /// <param name="getOptions">
    /// The <see cref="Soenneker.Stripe.OpenApiClient.V1.Invoiceitems.Item.WithInvoiceitemItemRequestBuilder.WithInvoiceitemItemRequestBuilderGetQueryParameters"/> to apply when fetching the item.
    /// </param>
    /// <param name="requestOptions">
    /// Optional <see cref="StripeRequestOptions"/> to control the Stripe API request.
    /// </param>
    /// <param name="cancellationToken">
    /// A <see cref="CancellationToken"/> to cancel the operation.
    /// </param>
    /// <returns>
    /// The requested <see cref="Invoiceitem"/>.
    /// </returns>
    ValueTask<Invoiceitem> Get(string invoiceItemId, Soenneker.Stripe.OpenApiClient.V1.Invoiceitems.Item.WithInvoiceitemItemRequestBuilder.WithInvoiceitemItemRequestBuilderGetQueryParameters getOptions, StripeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing <see cref="Invoiceitem"/> in Stripe.
    /// </summary>
    /// <param name="invoiceItemId">
    /// The identifier of the invoice item to update.
    /// </param>
    /// <param name="options">
    /// The <see cref="PostInvoiceitemsInvoiceitemXWwwFormUrlencodedRequest"/> specifying the changes.
    /// </param>
    /// <param name="requestOptions">
    /// Optional <see cref="StripeRequestOptions"/> to control the Stripe API request.
    /// </param>
    /// <param name="cancellationToken">
    /// A <see cref="CancellationToken"/> to cancel the operation.
    /// </param>
    /// <returns>
    /// The updated <see cref="Invoiceitem"/>.
    /// </returns>
    ValueTask<Invoiceitem> Update(string invoiceItemId, PostInvoiceitemsInvoiceitemXWwwFormUrlencodedRequest options, StripeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes an existing <see cref="Invoiceitem"/> from Stripe.
    /// </summary>
    /// <param name="invoiceItemId">
    /// The identifier of the invoice item to delete.
    /// </param>
    /// <param name="deleteOptions">
    /// The <see cref="DeleteInvoiceitemsInvoiceitemXWwwFormUrlencodedRequest"/> to apply when deleting the item.
    /// </param>
    /// <param name="requestOptions">
    /// Optional <see cref="StripeRequestOptions"/> to control the Stripe API request.
    /// </param>
    /// <param name="cancellationToken">
    /// A <see cref="CancellationToken"/> to cancel the operation.
    /// </param>
    /// <returns>
    /// The deleted <see cref="DeletedInvoiceitem"/>.
    /// </returns>
    ValueTask<DeletedInvoiceitem> Delete(string invoiceItemId, DeleteInvoiceitemsInvoiceitemXWwwFormUrlencodedRequest deleteOptions, StripeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists <see cref="Invoiceitem"/> objects according to the given filter.
    /// </summary>
    /// <param name="options">
    /// The <see cref="Soenneker.Stripe.OpenApiClient.V1.Invoiceitems.InvoiceitemsRequestBuilder.InvoiceitemsRequestBuilderGetQueryParameters"/> used to filter the list.
    /// </param>
    /// <param name="requestOptions">
    /// Optional <see cref="StripeRequestOptions"/> to control the Stripe API request.
    /// </param>
    /// <param name="cancellationToken">
    /// A <see cref="CancellationToken"/> to cancel the operation.
    /// </param>
    /// <returns>
    /// A <see cref="InvoicesItemsList"/> containing the matching invoice items.
    /// </returns>
    ValueTask<InvoicesItemsList> List(Soenneker.Stripe.OpenApiClient.V1.Invoiceitems.InvoiceitemsRequestBuilder.InvoiceitemsRequestBuilderGetQueryParameters options, StripeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default);
}
