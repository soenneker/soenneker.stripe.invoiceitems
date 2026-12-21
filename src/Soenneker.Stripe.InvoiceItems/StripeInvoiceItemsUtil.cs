using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions;
using Soenneker.Stripe.Client;
using Soenneker.Stripe.Client.Abstract;
using Soenneker.Stripe.OpenApiClient.Models;
using Soenneker.Stripe.InvoiceItems.Abstract;

namespace Soenneker.Stripe.InvoiceItems;

public sealed class StripeInvoiceItemsUtil(IStripeClientUtil client) : IStripeInvoiceItemsUtil
{
    public async ValueTask<Invoiceitem> Create(PostInvoiceitemsXWwwFormUrlencodedRequest options, StripeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default)
    {
        var api = await client.Get(cancellationToken);
        return await api.V1.Invoiceitems.PostAsync(options, GetHeaders(requestOptions), cancellationToken)
            ?? throw new InvalidOperationException("Stripe returned an empty response.");
    }

    public async ValueTask<Invoiceitem> Get(string id, Soenneker.Stripe.OpenApiClient.V1.Invoiceitems.Item.WithInvoiceitemItemRequestBuilder.WithInvoiceitemItemRequestBuilderGetQueryParameters options, StripeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default)
    {
        var api = await client.Get(cancellationToken);
        return await api.V1.Invoiceitems[id].GetAsync(c => { c.QueryParameters = options; requestOptions?.Apply(c.Headers); }, cancellationToken)
            ?? throw new InvalidOperationException("Stripe returned an empty response.");
    }

    public async ValueTask<Invoiceitem> Update(string id, PostInvoiceitemsInvoiceitemXWwwFormUrlencodedRequest options, StripeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default)
    {
        var api = await client.Get(cancellationToken);
        return await api.V1.Invoiceitems[id].PostAsync(options, GetHeaders(requestOptions), cancellationToken)
            ?? throw new InvalidOperationException("Stripe returned an empty response.");
    }

    public async ValueTask<DeletedInvoiceitem> Delete(string id, DeleteInvoiceitemsInvoiceitemXWwwFormUrlencodedRequest options, StripeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default)
    {
        var api = await client.Get(cancellationToken);
        return await api.V1.Invoiceitems[id].DeleteAsync(options, GetHeaders(requestOptions), cancellationToken)
            ?? throw new InvalidOperationException("Stripe returned an empty response.");
    }

    public async ValueTask<InvoicesItemsList> List(Soenneker.Stripe.OpenApiClient.V1.Invoiceitems.InvoiceitemsRequestBuilder.InvoiceitemsRequestBuilderGetQueryParameters options, StripeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default)
    {
        var api = await client.Get(cancellationToken);
        return await api.V1.Invoiceitems.GetAsync(c => { c.QueryParameters = options; requestOptions?.Apply(c.Headers); }, cancellationToken)
            ?? throw new InvalidOperationException("Stripe returned an empty response.");
    }

    private static Action<RequestConfiguration<DefaultQueryParameters>>? GetHeaders(StripeRequestOptions? options) =>
        options is null || (string.IsNullOrWhiteSpace(options.IdempotencyKey) && string.IsNullOrWhiteSpace(options.StripeAccount))
            ? null
            : ConfigureHeaders(options);

    private static Action<RequestConfiguration<DefaultQueryParameters>> ConfigureHeaders(StripeRequestOptions options) =>
        config => options.Apply(config.Headers);

    public void Dispose() { }
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
