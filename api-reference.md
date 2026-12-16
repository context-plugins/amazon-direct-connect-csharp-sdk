# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonDirectConnectClient](src/AmazonDirectConnect/AmazonDirectConnectClient.cs)

## AwsDirectConnect

> Source: [AwsDirectConnect](src/AmazonDirectConnect/Api/AwsDirectConnect.cs)

<details>
<summary><code>Task AcceptDirectConnectGatewayAssociationProposal(AcceptDirectConnectGatewayAssociationProposalOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accepts a proposal request to attach a virtual private gateway or transit gateway to a Direct Connect gateway.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.AcceptDirectConnectGatewayAssociationProposal(
        new AcceptDirectConnectGatewayAssociationProposalOperationRequest
        {
            XAmzTarget = XAmzTarget.OvertureServiceAcceptDirectConnectGatewayAssociationProposal,
        });
}
catch (ApiException<AcceptDirectConnectGatewayAssociationProposalError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.AcceptDirectConnectGatewayAssociationProposalAsResult(
    new AcceptDirectConnectGatewayAssociationProposalOperationRequest
    {
        XAmzTarget = XAmzTarget.OvertureServiceAcceptDirectConnectGatewayAssociationProposal,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptDirectConnectGatewayAssociationProposalOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/AcceptDirectConnectGatewayAssociationProposalOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[AcceptDirectConnectGatewayAssociationProposalError](src/AmazonDirectConnect/Errors/AcceptDirectConnectGatewayAssociationProposalError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AcceptDirectConnectGatewayAssociationProposalError&gt;&gt; AcceptDirectConnectGatewayAssociationProposalAsResult(AcceptDirectConnectGatewayAssociationProposalOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AllocateConnectionOnInterconnect(AllocateConnectionOnInterconnectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deprecated. Use AllocateHostedConnection instead. Creates a hosted connection on an interconnect. Allocates a VLAN number and a specified amount of bandwidth for use by a hosted connection on the specified interconnect. Intended for use by Direct Connect Partners only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.AllocateConnectionOnInterconnect(new AllocateConnectionOnInterconnectOperationRequest
    {
        XAmzTarget = XAmzTargetAllocateConnectionOnInterconnect.OvertureServiceAllocateConnectionOnInterconnect,
    });
}
catch (ApiException<AllocateConnectionOnInterconnectError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.AllocateConnectionOnInterconnectAsResult(
    new AllocateConnectionOnInterconnectOperationRequest
    {
        XAmzTarget = XAmzTargetAllocateConnectionOnInterconnect.OvertureServiceAllocateConnectionOnInterconnect,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AllocateConnectionOnInterconnectOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/AllocateConnectionOnInterconnectOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[AllocateConnectionOnInterconnectError](src/AmazonDirectConnect/Errors/AllocateConnectionOnInterconnectError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AllocateConnectionOnInterconnectError&gt;&gt; AllocateConnectionOnInterconnectAsResult(AllocateConnectionOnInterconnectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AllocateHostedConnection(AllocateHostedConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a hosted connection on the specified interconnect or a link aggregation group (LAG) of interconnects. Allocates a VLAN number and a specified amount of capacity (bandwidth) for use by a hosted connection on the specified interconnect or LAG of interconnects. Amazon Web Services polices the hosted connection for the specified capacity and the Direct Connect Partner must also police the hosted connection for the specified capacity. Intended for use by Direct Connect Partners only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.AllocateHostedConnection(new AllocateHostedConnectionOperationRequest
    {
        XAmzTarget = XAmzTargetAllocateHostedConnection.OvertureServiceAllocateHostedConnection,
    });
}
catch (ApiException<AllocateHostedConnectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.AllocateHostedConnectionAsResult(new AllocateHostedConnectionOperationRequest
{
    XAmzTarget = XAmzTargetAllocateHostedConnection.OvertureServiceAllocateHostedConnection,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AllocateHostedConnectionOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/AllocateHostedConnectionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[AllocateHostedConnectionError](src/AmazonDirectConnect/Errors/AllocateHostedConnectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AllocateHostedConnectionError&gt;&gt; AllocateHostedConnectionAsResult(AllocateHostedConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AllocatePrivateVirtualInterface(AllocatePrivateVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provisions a private virtual interface to be owned by the specified Amazon Web Services account. Virtual interfaces created using this action must be confirmed by the owner using ConfirmPrivateVirtualInterface. Until then, the virtual interface is in the Confirming state and is not available to handle traffic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.AllocatePrivateVirtualInterface(new AllocatePrivateVirtualInterfaceOperationRequest
    {
        XAmzTarget = XAmzTargetAllocatePrivateVirtualInterface.OvertureServiceAllocatePrivateVirtualInterface,
    });
}
catch (ApiException<AllocatePrivateVirtualInterfaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.AllocatePrivateVirtualInterfaceAsResult(
    new AllocatePrivateVirtualInterfaceOperationRequest
    {
        XAmzTarget = XAmzTargetAllocatePrivateVirtualInterface.OvertureServiceAllocatePrivateVirtualInterface,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AllocatePrivateVirtualInterfaceOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/AllocatePrivateVirtualInterfaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[AllocatePrivateVirtualInterfaceError](src/AmazonDirectConnect/Errors/AllocatePrivateVirtualInterfaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AllocatePrivateVirtualInterfaceError&gt;&gt; AllocatePrivateVirtualInterfaceAsResult(AllocatePrivateVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AllocatePublicVirtualInterface(AllocatePublicVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provisions a public virtual interface to be owned by the specified Amazon Web Services account. The owner of a connection calls this function to provision a public virtual interface to be owned by the specified Amazon Web Services account. Virtual interfaces created using this function must be confirmed by the owner using ConfirmPublicVirtualInterface. Until this step has been completed, the virtual interface is in the confirming state and is not available to handle traffic. When creating an IPv6 public virtual interface, omit the Amazon address and customer address. IPv6 addresses are automatically assigned from the Amazon pool of IPv6 addresses; you cannot specify custom IPv6 addresses.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.AllocatePublicVirtualInterface(new AllocatePublicVirtualInterfaceOperationRequest
    {
        XAmzTarget = XAmzTargetAllocatePublicVirtualInterface.OvertureServiceAllocatePublicVirtualInterface,
    });
}
catch (ApiException<AllocatePublicVirtualInterfaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.AllocatePublicVirtualInterfaceAsResult(
    new AllocatePublicVirtualInterfaceOperationRequest
    {
        XAmzTarget = XAmzTargetAllocatePublicVirtualInterface.OvertureServiceAllocatePublicVirtualInterface,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AllocatePublicVirtualInterfaceOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/AllocatePublicVirtualInterfaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[AllocatePublicVirtualInterfaceError](src/AmazonDirectConnect/Errors/AllocatePublicVirtualInterfaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AllocatePublicVirtualInterfaceError&gt;&gt; AllocatePublicVirtualInterfaceAsResult(AllocatePublicVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AllocateTransitVirtualInterface(AllocateTransitVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provisions a transit virtual interface to be owned by the specified Amazon Web Services account. Use this type of interface to connect a transit gateway to your Direct Connect gateway. The owner of a connection provisions a transit virtual interface to be owned by the specified Amazon Web Services account. After you create a transit virtual interface, it must be confirmed by the owner using ConfirmTransitVirtualInterface. Until this step has been completed, the transit virtual interface is in the requested state and is not available to handle traffic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.AllocateTransitVirtualInterface(new AllocateTransitVirtualInterfaceOperationRequest
    {
        XAmzTarget = XAmzTargetAllocateTransitVirtualInterface.OvertureServiceAllocateTransitVirtualInterface,
    });
}
catch (ApiException<AllocateTransitVirtualInterfaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.AllocateTransitVirtualInterfaceAsResult(
    new AllocateTransitVirtualInterfaceOperationRequest
    {
        XAmzTarget = XAmzTargetAllocateTransitVirtualInterface.OvertureServiceAllocateTransitVirtualInterface,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AllocateTransitVirtualInterfaceOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/AllocateTransitVirtualInterfaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[AllocateTransitVirtualInterfaceError](src/AmazonDirectConnect/Errors/AllocateTransitVirtualInterfaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AllocateTransitVirtualInterfaceError&gt;&gt; AllocateTransitVirtualInterfaceAsResult(AllocateTransitVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AssociateConnectionWithLag(AssociateConnectionWithLagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates an existing connection with a link aggregation group (LAG). The connection is interrupted and re-established as a member of the LAG (connectivity to Amazon Web Services is interrupted). The connection must be hosted on the same Direct Connect endpoint as the LAG, and its bandwidth must match the bandwidth for the LAG. You can re-associate a connection that's currently associated with a different LAG; however, if removing the connection would cause the original LAG to fall below its setting for minimum number of operational connections, the request fails. Any virtual interfaces that are directly associated with the connection are automatically re-associated with the LAG. If the connection was originally associated with a different LAG, the virtual interfaces remain associated with the original LAG. For interconnects, any hosted connections are automatically re-associated with the LAG. If the interconnect was originally associated with a different LAG, the hosted connections remain associated with the original LAG.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.AssociateConnectionWithLag(new AssociateConnectionWithLagOperationRequest
    {
        XAmzTarget = XAmzTargetAssociateConnectionWithLag.OvertureServiceAssociateConnectionWithLag,
    });
}
catch (ApiException<AssociateConnectionWithLagError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.AssociateConnectionWithLagAsResult(
    new AssociateConnectionWithLagOperationRequest
    {
        XAmzTarget = XAmzTargetAssociateConnectionWithLag.OvertureServiceAssociateConnectionWithLag,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateConnectionWithLagOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/AssociateConnectionWithLagOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[AssociateConnectionWithLagError](src/AmazonDirectConnect/Errors/AssociateConnectionWithLagError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AssociateConnectionWithLagError&gt;&gt; AssociateConnectionWithLagAsResult(AssociateConnectionWithLagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AssociateHostedConnection(AssociateHostedConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a hosted connection and its virtual interfaces with a link aggregation group (LAG) or interconnect. If the target interconnect or LAG has an existing hosted connection with a conflicting VLAN number or IP address, the operation fails. This action temporarily interrupts the hosted connection's connectivity to Amazon Web Services as it is being migrated. Intended for use by Direct Connect Partners only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.AssociateHostedConnection(new AssociateHostedConnectionOperationRequest
    {
        XAmzTarget = XAmzTargetAssociateHostedConnection.OvertureServiceAssociateHostedConnection,
    });
}
catch (ApiException<AssociateHostedConnectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.AssociateHostedConnectionAsResult(
    new AssociateHostedConnectionOperationRequest
    {
        XAmzTarget = XAmzTargetAssociateHostedConnection.OvertureServiceAssociateHostedConnection,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateHostedConnectionOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/AssociateHostedConnectionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[AssociateHostedConnectionError](src/AmazonDirectConnect/Errors/AssociateHostedConnectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AssociateHostedConnectionError&gt;&gt; AssociateHostedConnectionAsResult(AssociateHostedConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AssociateMacSecKey(AssociateMacSecKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a MAC Security (MACsec) Connection Key Name (CKN)/ Connectivity Association Key (CAK) pair with a Direct Connect connection. You must supply either the secretARN, or the CKN/CAK (ckn and cak) pair in the request. For information about MAC Security (MACsec) key considerations, see MACsec pre-shared CKN/CAK key considerations in the Direct Connect User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.AssociateMacSecKey(new AssociateMacSecKeyOperationRequest
    {
        XAmzTarget = XAmzTargetAssociateMacSecKey.OvertureServiceAssociateMacSecKey,
    });
}
catch (ApiException<AssociateMacSecKeyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.AssociateMacSecKeyAsResult(new AssociateMacSecKeyOperationRequest
{
    XAmzTarget = XAmzTargetAssociateMacSecKey.OvertureServiceAssociateMacSecKey,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateMacSecKeyOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/AssociateMacSecKeyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[AssociateMacSecKeyError](src/AmazonDirectConnect/Errors/AssociateMacSecKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AssociateMacSecKeyError&gt;&gt; AssociateMacSecKeyAsResult(AssociateMacSecKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AssociateVirtualInterface(AssociateVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a virtual interface with a specified link aggregation group (LAG) or connection. Connectivity to Amazon Web Services is temporarily interrupted as the virtual interface is being migrated. If the target connection or LAG has an associated virtual interface with a conflicting VLAN number or a conflicting IP address, the operation fails. Virtual interfaces associated with a hosted connection cannot be associated with a LAG; hosted connections must be migrated along with their virtual interfaces using AssociateHostedConnection. To reassociate a virtual interface to a new connection or LAG, the requester must own either the virtual interface itself or the connection to which the virtual interface is currently associated. Additionally, the requester must own the connection or LAG for the association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.AssociateVirtualInterface(new AssociateVirtualInterfaceOperationRequest
    {
        XAmzTarget = XAmzTargetAssociateVirtualInterface.OvertureServiceAssociateVirtualInterface,
    });
}
catch (ApiException<AssociateVirtualInterfaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.AssociateVirtualInterfaceAsResult(
    new AssociateVirtualInterfaceOperationRequest
    {
        XAmzTarget = XAmzTargetAssociateVirtualInterface.OvertureServiceAssociateVirtualInterface,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateVirtualInterfaceOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/AssociateVirtualInterfaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[AssociateVirtualInterfaceError](src/AmazonDirectConnect/Errors/AssociateVirtualInterfaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AssociateVirtualInterfaceError&gt;&gt; AssociateVirtualInterfaceAsResult(AssociateVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ConfirmConnection(ConfirmConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Confirms the creation of the specified hosted connection on an interconnect. Upon creation, the hosted connection is initially in the Ordering state, and remains in this state until the owner confirms creation of the hosted connection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.ConfirmConnection(new ConfirmConnectionOperationRequest
    {
        XAmzTarget = XAmzTargetConfirmConnection.OvertureServiceConfirmConnection,
    });
}
catch (ApiException<ConfirmConnectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.ConfirmConnectionAsResult(new ConfirmConnectionOperationRequest
{
    XAmzTarget = XAmzTargetConfirmConnection.OvertureServiceConfirmConnection,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfirmConnectionOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/ConfirmConnectionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[ConfirmConnectionError](src/AmazonDirectConnect/Errors/ConfirmConnectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ConfirmConnectionError&gt;&gt; ConfirmConnectionAsResult(ConfirmConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ConfirmCustomerAgreement(ConfirmCustomerAgreementOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The confirmation of the terms of agreement when creating the connection/link aggregation group (LAG).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.ConfirmCustomerAgreement(new ConfirmCustomerAgreementOperationRequest
    {
        XAmzTarget = XAmzTargetConfirmCustomerAgreement.OvertureServiceConfirmCustomerAgreement,
    });
}
catch (ApiException<ConfirmCustomerAgreementError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.ConfirmCustomerAgreementAsResult(new ConfirmCustomerAgreementOperationRequest
{
    XAmzTarget = XAmzTargetConfirmCustomerAgreement.OvertureServiceConfirmCustomerAgreement,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfirmCustomerAgreementOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/ConfirmCustomerAgreementOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[ConfirmCustomerAgreementError](src/AmazonDirectConnect/Errors/ConfirmCustomerAgreementError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ConfirmCustomerAgreementError&gt;&gt; ConfirmCustomerAgreementAsResult(ConfirmCustomerAgreementOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ConfirmPrivateVirtualInterface(ConfirmPrivateVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accepts ownership of a private virtual interface created by another Amazon Web Services account. After the virtual interface owner makes this call, the virtual interface is created and attached to the specified virtual private gateway or Direct Connect gateway, and is made available to handle traffic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.ConfirmPrivateVirtualInterface(new ConfirmPrivateVirtualInterfaceOperationRequest
    {
        XAmzTarget = XAmzTargetConfirmPrivateVirtualInterface.OvertureServiceConfirmPrivateVirtualInterface,
    });
}
catch (ApiException<ConfirmPrivateVirtualInterfaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.ConfirmPrivateVirtualInterfaceAsResult(
    new ConfirmPrivateVirtualInterfaceOperationRequest
    {
        XAmzTarget = XAmzTargetConfirmPrivateVirtualInterface.OvertureServiceConfirmPrivateVirtualInterface,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfirmPrivateVirtualInterfaceOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/ConfirmPrivateVirtualInterfaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[ConfirmPrivateVirtualInterfaceError](src/AmazonDirectConnect/Errors/ConfirmPrivateVirtualInterfaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ConfirmPrivateVirtualInterfaceError&gt;&gt; ConfirmPrivateVirtualInterfaceAsResult(ConfirmPrivateVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ConfirmPublicVirtualInterface(ConfirmPublicVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accepts ownership of a public virtual interface created by another Amazon Web Services account. After the virtual interface owner makes this call, the specified virtual interface is created and made available to handle traffic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.ConfirmPublicVirtualInterface(new ConfirmPublicVirtualInterfaceOperationRequest
    {
        XAmzTarget = XAmzTargetConfirmPublicVirtualInterface.OvertureServiceConfirmPublicVirtualInterface,
    });
}
catch (ApiException<ConfirmPublicVirtualInterfaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.ConfirmPublicVirtualInterfaceAsResult(
    new ConfirmPublicVirtualInterfaceOperationRequest
    {
        XAmzTarget = XAmzTargetConfirmPublicVirtualInterface.OvertureServiceConfirmPublicVirtualInterface,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfirmPublicVirtualInterfaceOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/ConfirmPublicVirtualInterfaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[ConfirmPublicVirtualInterfaceError](src/AmazonDirectConnect/Errors/ConfirmPublicVirtualInterfaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ConfirmPublicVirtualInterfaceError&gt;&gt; ConfirmPublicVirtualInterfaceAsResult(ConfirmPublicVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ConfirmTransitVirtualInterface(ConfirmTransitVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accepts ownership of a transit virtual interface created by another Amazon Web Services account. After the owner of the transit virtual interface makes this call, the specified transit virtual interface is created and made available to handle traffic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.ConfirmTransitVirtualInterface(new ConfirmTransitVirtualInterfaceOperationRequest
    {
        XAmzTarget = XAmzTargetConfirmTransitVirtualInterface.OvertureServiceConfirmTransitVirtualInterface,
    });
}
catch (ApiException<ConfirmTransitVirtualInterfaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.ConfirmTransitVirtualInterfaceAsResult(
    new ConfirmTransitVirtualInterfaceOperationRequest
    {
        XAmzTarget = XAmzTargetConfirmTransitVirtualInterface.OvertureServiceConfirmTransitVirtualInterface,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfirmTransitVirtualInterfaceOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/ConfirmTransitVirtualInterfaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[ConfirmTransitVirtualInterfaceError](src/AmazonDirectConnect/Errors/ConfirmTransitVirtualInterfaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ConfirmTransitVirtualInterfaceError&gt;&gt; ConfirmTransitVirtualInterfaceAsResult(ConfirmTransitVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateBgpPeer(CreateBgpPeerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a BGP peer on the specified virtual interface. You must create a BGP peer for the corresponding address family (IPv4/IPv6) in order to access Amazon Web Services resources that also use that address family. If logical redundancy is not supported by the connection, interconnect, or LAG, the BGP peer cannot be in the same address family as an existing BGP peer on the virtual interface. When creating a IPv6 BGP peer, omit the Amazon address and customer address. IPv6 addresses are automatically assigned from the Amazon pool of IPv6 addresses; you cannot specify custom IPv6 addresses. If you let Amazon Web Services auto-assign IPv4 addresses, a /30 CIDR will be allocated from 169.254.0.0/16. Amazon Web Services does not recommend this option if you intend to use the customer router peer IP address as the source and destination for traffic. Instead you should use RFC 1918 or other addressing, and specify the address yourself. For more information about RFC 1918 see Address Allocation for Private Internets. For a public virtual interface, the Autonomous System Number (ASN) must be private or already on the allow list for the virtual interface.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.CreateBgpPeer(new CreateBgpPeerOperationRequest
    {
        XAmzTarget = XAmzTargetCreateBgpPeer.OvertureServiceCreateBgpPeer,
    });
}
catch (ApiException<CreateBgpPeerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.CreateBgpPeerAsResult(new CreateBgpPeerOperationRequest
{
    XAmzTarget = XAmzTargetCreateBgpPeer.OvertureServiceCreateBgpPeer,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBgpPeerOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/CreateBgpPeerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[CreateBgpPeerError](src/AmazonDirectConnect/Errors/CreateBgpPeerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateBgpPeerError&gt;&gt; CreateBgpPeerAsResult(CreateBgpPeerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateConnection(CreateConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a connection between a customer network and a specific Direct Connect location. A connection links your internal network to an Direct Connect location over a standard Ethernet fiber-optic cable. One end of the cable is connected to your router, the other to an Direct Connect router. To find the locations for your Region, use DescribeLocations. You can automatically add the new connection to a link aggregation group (LAG) by specifying a LAG ID in the request. This ensures that the new connection is allocated on the same Direct Connect endpoint that hosts the specified LAG. If there are no available ports on the endpoint, the request fails and no connection is created.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.CreateConnection(new CreateConnectionOperationRequest
    {
        XAmzTarget = XAmzTargetCreateConnection.OvertureServiceCreateConnection,
    });
}
catch (ApiException<CreateConnectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.CreateConnectionAsResult(new CreateConnectionOperationRequest
{
    XAmzTarget = XAmzTargetCreateConnection.OvertureServiceCreateConnection,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConnectionOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/CreateConnectionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[CreateConnectionError](src/AmazonDirectConnect/Errors/CreateConnectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateConnectionError&gt;&gt; CreateConnectionAsResult(CreateConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateDirectConnectGateway(CreateDirectConnectGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a Direct Connect gateway, which is an intermediate object that enables you to connect a set of virtual interfaces and virtual private gateways. A Direct Connect gateway is global and visible in any Amazon Web Services Region after it is created. The virtual interfaces and virtual private gateways that are connected through a Direct Connect gateway can be in different Amazon Web Services Regions. This enables you to connect to a VPC in any Region, regardless of the Region in which the virtual interfaces are located, and pass traffic between them.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.CreateDirectConnectGateway(new CreateDirectConnectGatewayOperationRequest
    {
        XAmzTarget = XAmzTargetCreateDirectConnectGateway.OvertureServiceCreateDirectConnectGateway,
    });
}
catch (ApiException<CreateDirectConnectGatewayError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.CreateDirectConnectGatewayAsResult(
    new CreateDirectConnectGatewayOperationRequest
    {
        XAmzTarget = XAmzTargetCreateDirectConnectGateway.OvertureServiceCreateDirectConnectGateway,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDirectConnectGatewayOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/CreateDirectConnectGatewayOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[CreateDirectConnectGatewayError](src/AmazonDirectConnect/Errors/CreateDirectConnectGatewayError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDirectConnectGatewayError&gt;&gt; CreateDirectConnectGatewayAsResult(CreateDirectConnectGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateDirectConnectGatewayAssociation(CreateDirectConnectGatewayAssociationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an association between a Direct Connect gateway and a virtual private gateway. The virtual private gateway must be attached to a VPC and must not be associated with another Direct Connect gateway.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.CreateDirectConnectGatewayAssociation(
        new CreateDirectConnectGatewayAssociationOperationRequest
        {
            XAmzTarget = XAmzTargetCreateDirectConnectGatewayAssociation.OvertureServiceCreateDirectConnectGatewayAssociation,
        });
}
catch (ApiException<CreateDirectConnectGatewayAssociationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.CreateDirectConnectGatewayAssociationAsResult(
    new CreateDirectConnectGatewayAssociationOperationRequest
    {
        XAmzTarget = XAmzTargetCreateDirectConnectGatewayAssociation.OvertureServiceCreateDirectConnectGatewayAssociation,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDirectConnectGatewayAssociationOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/CreateDirectConnectGatewayAssociationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[CreateDirectConnectGatewayAssociationError](src/AmazonDirectConnect/Errors/CreateDirectConnectGatewayAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDirectConnectGatewayAssociationError&gt;&gt; CreateDirectConnectGatewayAssociationAsResult(CreateDirectConnectGatewayAssociationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateDirectConnectGatewayAssociationProposal(CreateDirectConnectGatewayAssociationProposalOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a proposal to associate the specified virtual private gateway or transit gateway with the specified Direct Connect gateway. You can associate a Direct Connect gateway and virtual private gateway or transit gateway that is owned by any Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.CreateDirectConnectGatewayAssociationProposal(
        new CreateDirectConnectGatewayAssociationProposalOperationRequest
        {
            XAmzTarget = XAmzTargetCreateDirectConnectGatewayAssociationProposal.OvertureServiceCreateDirectConnectGatewayAssociationProposal,
        });
}
catch (ApiException<CreateDirectConnectGatewayAssociationProposalError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.CreateDirectConnectGatewayAssociationProposalAsResult(
    new CreateDirectConnectGatewayAssociationProposalOperationRequest
    {
        XAmzTarget = XAmzTargetCreateDirectConnectGatewayAssociationProposal.OvertureServiceCreateDirectConnectGatewayAssociationProposal,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDirectConnectGatewayAssociationProposalOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/CreateDirectConnectGatewayAssociationProposalOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[CreateDirectConnectGatewayAssociationProposalError](src/AmazonDirectConnect/Errors/CreateDirectConnectGatewayAssociationProposalError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDirectConnectGatewayAssociationProposalError&gt;&gt; CreateDirectConnectGatewayAssociationProposalAsResult(CreateDirectConnectGatewayAssociationProposalOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateInterconnect(CreateInterconnectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an interconnect between an Direct Connect Partner's network and a specific Direct Connect location. An interconnect is a connection that is capable of hosting other connections. The Direct Connect Partner can use an interconnect to provide Direct Connect hosted connections to customers through their own network services. Like a standard connection, an interconnect links the partner's network to an Direct Connect location over a standard Ethernet fiber-optic cable. One end is connected to the partner's router, the other to an Direct Connect router. You can automatically add the new interconnect to a link aggregation group (LAG) by specifying a LAG ID in the request. This ensures that the new interconnect is allocated on the same Direct Connect endpoint that hosts the specified LAG. If there are no available ports on the endpoint, the request fails and no interconnect is created. For each end customer, the Direct Connect Partner provisions a connection on their interconnect by calling AllocateHostedConnection. The end customer can then connect to Amazon Web Services resources by creating a virtual interface on their connection, using the VLAN assigned to them by the Direct Co

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.CreateInterconnect(new CreateInterconnectOperationRequest
    {
        XAmzTarget = XAmzTargetCreateInterconnect.OvertureServiceCreateInterconnect,
    });
}
catch (ApiException<CreateInterconnectError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.CreateInterconnectAsResult(new CreateInterconnectOperationRequest
{
    XAmzTarget = XAmzTargetCreateInterconnect.OvertureServiceCreateInterconnect,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateInterconnectOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/CreateInterconnectOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[CreateInterconnectError](src/AmazonDirectConnect/Errors/CreateInterconnectError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateInterconnectError&gt;&gt; CreateInterconnectAsResult(CreateInterconnectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateLag(CreateLagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a link aggregation group (LAG) with the specified number of bundled physical dedicated connections between the customer network and a specific Direct Connect location. A LAG is a logical interface that uses the Link Aggregation Control Protocol (LACP) to aggregate multiple interfaces, enabling you to treat them as a single interface. All connections in a LAG must use the same bandwidth (either 1Gbps, 10Gbps, 100Gbps, or 400Gbps) and must terminate at the same Direct Connect endpoint. You can have up to 10 dedicated connections per location. Regardless of this limit, if you request more connections for the LAG than Direct Connect can allocate on a single endpoint, no LAG is created.. You can specify an existing physical dedicated connection or interconnect to include in the LAG (which counts towards the total number of connections). Doing so interrupts the current physical dedicated connection, and re-establishes them as a member of the LAG. The LAG will be created on the same Direct Connect endpoint to which the dedicated connection terminates. Any virtual interfaces associated with the dedicated connection are automatically disassociated and re-associated with the LAG. The

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.CreateLag(new CreateLagOperationRequest
    {
        XAmzTarget = XAmzTargetCreateLag.OvertureServiceCreateLag,
    });
}
catch (ApiException<CreateLagError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.CreateLagAsResult(new CreateLagOperationRequest
{
    XAmzTarget = XAmzTargetCreateLag.OvertureServiceCreateLag,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLagOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/CreateLagOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[CreateLagError](src/AmazonDirectConnect/Errors/CreateLagError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateLagError&gt;&gt; CreateLagAsResult(CreateLagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreatePrivateVirtualInterface(CreatePrivateVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a private virtual interface. A virtual interface is the VLAN that transports Direct Connect traffic. A private virtual interface can be connected to either a Direct Connect gateway or a Virtual Private Gateway (VGW). Connecting the private virtual interface to a Direct Connect gateway enables the possibility for connecting to multiple VPCs, including VPCs in different Amazon Web Services Regions. Connecting the private virtual interface to a VGW only provides access to a single VPC within the same Region. Setting the MTU of a virtual interface to 8500 (jumbo frames) can cause an update to the underlying physical connection if it wasn't updated to support jumbo frames. Updating the connection disrupts network connectivity for all virtual interfaces associated with the connection for up to 30 seconds. To check whether your connection supports jumbo frames, call DescribeConnections. To check whether your virtual interface supports jumbo frames, call DescribeVirtualInterfaces.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.CreatePrivateVirtualInterface(new CreatePrivateVirtualInterfaceOperationRequest
    {
        XAmzTarget = XAmzTargetCreatePrivateVirtualInterface.OvertureServiceCreatePrivateVirtualInterface,
    });
}
catch (ApiException<CreatePrivateVirtualInterfaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.CreatePrivateVirtualInterfaceAsResult(
    new CreatePrivateVirtualInterfaceOperationRequest
    {
        XAmzTarget = XAmzTargetCreatePrivateVirtualInterface.OvertureServiceCreatePrivateVirtualInterface,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePrivateVirtualInterfaceOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/CreatePrivateVirtualInterfaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[CreatePrivateVirtualInterfaceError](src/AmazonDirectConnect/Errors/CreatePrivateVirtualInterfaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreatePrivateVirtualInterfaceError&gt;&gt; CreatePrivateVirtualInterfaceAsResult(CreatePrivateVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreatePublicVirtualInterface(CreatePublicVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a public virtual interface. A virtual interface is the VLAN that transports Direct Connect traffic. A public virtual interface supports sending traffic to public services of Amazon Web Services such as Amazon S3. When creating an IPv6 public virtual interface (addressFamily is ipv6), leave the customer and amazon address fields blank to use auto-assigned IPv6 space. Custom IPv6 addresses are not supported.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.CreatePublicVirtualInterface(new CreatePublicVirtualInterfaceOperationRequest
    {
        XAmzTarget = XAmzTargetCreatePublicVirtualInterface.OvertureServiceCreatePublicVirtualInterface,
    });
}
catch (ApiException<CreatePublicVirtualInterfaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.CreatePublicVirtualInterfaceAsResult(
    new CreatePublicVirtualInterfaceOperationRequest
    {
        XAmzTarget = XAmzTargetCreatePublicVirtualInterface.OvertureServiceCreatePublicVirtualInterface,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePublicVirtualInterfaceOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/CreatePublicVirtualInterfaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[CreatePublicVirtualInterfaceError](src/AmazonDirectConnect/Errors/CreatePublicVirtualInterfaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreatePublicVirtualInterfaceError&gt;&gt; CreatePublicVirtualInterfaceAsResult(CreatePublicVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateTransitVirtualInterface(CreateTransitVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a transit virtual interface. A transit virtual interface should be used to access one or more transit gateways associated with Direct Connect gateways. A transit virtual interface enables the connection of multiple VPCs attached to a transit gateway to a Direct Connect gateway. If you associate your transit gateway with one or more Direct Connect gateways, the Autonomous System Number (ASN) used by the transit gateway and the Direct Connect gateway must be different. For example, if you use the default ASN 64512 for both your the transit gateway and Direct Connect gateway, the association request fails. A jumbo MTU value must be either 1500 or 8500. No other values will be accepted. Setting the MTU of a virtual interface to 8500 (jumbo frames) can cause an update to the underlying physical connection if it wasn't updated to support jumbo frames. Updating the connection disrupts network connectivity for all virtual interfaces associated with the connection for up to 30 seconds. To check whether your connection supports jumbo frames, call DescribeConnections. To check whether your virtual interface supports jumbo frames, call DescribeVirtualInterfaces.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.CreateTransitVirtualInterface(new CreateTransitVirtualInterfaceOperationRequest
    {
        XAmzTarget = XAmzTargetCreateTransitVirtualInterface.OvertureServiceCreateTransitVirtualInterface,
    });
}
catch (ApiException<CreateTransitVirtualInterfaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.CreateTransitVirtualInterfaceAsResult(
    new CreateTransitVirtualInterfaceOperationRequest
    {
        XAmzTarget = XAmzTargetCreateTransitVirtualInterface.OvertureServiceCreateTransitVirtualInterface,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTransitVirtualInterfaceOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/CreateTransitVirtualInterfaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[CreateTransitVirtualInterfaceError](src/AmazonDirectConnect/Errors/CreateTransitVirtualInterfaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateTransitVirtualInterfaceError&gt;&gt; CreateTransitVirtualInterfaceAsResult(CreateTransitVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteBgpPeer(DeleteBgpPeerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified BGP peer on the specified virtual interface with the specified customer address and ASN. You cannot delete the last BGP peer from a virtual interface.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DeleteBgpPeer(new DeleteBgpPeerOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteBgpPeer.OvertureServiceDeleteBgpPeer,
    });
}
catch (ApiException<DeleteBgpPeerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DeleteBgpPeerAsResult(new DeleteBgpPeerOperationRequest
{
    XAmzTarget = XAmzTargetDeleteBgpPeer.OvertureServiceDeleteBgpPeer,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteBgpPeerOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DeleteBgpPeerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DeleteBgpPeerError](src/AmazonDirectConnect/Errors/DeleteBgpPeerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteBgpPeerError&gt;&gt; DeleteBgpPeerAsResult(DeleteBgpPeerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteConnection(DeleteConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified connection. Deleting a connection only stops the Direct Connect port hour and data transfer charges. If you are partnering with any third parties to connect with the Direct Connect location, you must cancel your service with them separately.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DeleteConnection(new DeleteConnectionOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteConnection.OvertureServiceDeleteConnection,
    });
}
catch (ApiException<DeleteConnectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DeleteConnectionAsResult(new DeleteConnectionOperationRequest
{
    XAmzTarget = XAmzTargetDeleteConnection.OvertureServiceDeleteConnection,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConnectionOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DeleteConnectionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DeleteConnectionError](src/AmazonDirectConnect/Errors/DeleteConnectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteConnectionError&gt;&gt; DeleteConnectionAsResult(DeleteConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDirectConnectGateway(DeleteDirectConnectGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified Direct Connect gateway. You must first delete all virtual interfaces that are attached to the Direct Connect gateway and disassociate all virtual private gateways associated with the Direct Connect gateway.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DeleteDirectConnectGateway(new DeleteDirectConnectGatewayOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteDirectConnectGateway.OvertureServiceDeleteDirectConnectGateway,
    });
}
catch (ApiException<DeleteDirectConnectGatewayError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DeleteDirectConnectGatewayAsResult(
    new DeleteDirectConnectGatewayOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteDirectConnectGateway.OvertureServiceDeleteDirectConnectGateway,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDirectConnectGatewayOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DeleteDirectConnectGatewayOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DeleteDirectConnectGatewayError](src/AmazonDirectConnect/Errors/DeleteDirectConnectGatewayError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDirectConnectGatewayError&gt;&gt; DeleteDirectConnectGatewayAsResult(DeleteDirectConnectGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDirectConnectGatewayAssociation(DeleteDirectConnectGatewayAssociationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the association between the specified Direct Connect gateway and virtual private gateway. We recommend that you specify the associationID to delete the association. Alternatively, if you own virtual gateway and a Direct Connect gateway association, you can specify the virtualGatewayId and directConnectGatewayId to delete an association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DeleteDirectConnectGatewayAssociation(
        new DeleteDirectConnectGatewayAssociationOperationRequest
        {
            XAmzTarget = XAmzTargetDeleteDirectConnectGatewayAssociation.OvertureServiceDeleteDirectConnectGatewayAssociation,
        });
}
catch (ApiException<DeleteDirectConnectGatewayAssociationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DeleteDirectConnectGatewayAssociationAsResult(
    new DeleteDirectConnectGatewayAssociationOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteDirectConnectGatewayAssociation.OvertureServiceDeleteDirectConnectGatewayAssociation,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDirectConnectGatewayAssociationOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DeleteDirectConnectGatewayAssociationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DeleteDirectConnectGatewayAssociationError](src/AmazonDirectConnect/Errors/DeleteDirectConnectGatewayAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDirectConnectGatewayAssociationError&gt;&gt; DeleteDirectConnectGatewayAssociationAsResult(DeleteDirectConnectGatewayAssociationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDirectConnectGatewayAssociationProposal(DeleteDirectConnectGatewayAssociationProposalOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the association proposal request between the specified Direct Connect gateway and virtual private gateway or transit gateway.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DeleteDirectConnectGatewayAssociationProposal(
        new DeleteDirectConnectGatewayAssociationProposalOperationRequest
        {
            XAmzTarget = XAmzTargetDeleteDirectConnectGatewayAssociationProposal.OvertureServiceDeleteDirectConnectGatewayAssociationProposal,
        });
}
catch (ApiException<DeleteDirectConnectGatewayAssociationProposalError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DeleteDirectConnectGatewayAssociationProposalAsResult(
    new DeleteDirectConnectGatewayAssociationProposalOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteDirectConnectGatewayAssociationProposal.OvertureServiceDeleteDirectConnectGatewayAssociationProposal,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDirectConnectGatewayAssociationProposalOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DeleteDirectConnectGatewayAssociationProposalOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DeleteDirectConnectGatewayAssociationProposalError](src/AmazonDirectConnect/Errors/DeleteDirectConnectGatewayAssociationProposalError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDirectConnectGatewayAssociationProposalError&gt;&gt; DeleteDirectConnectGatewayAssociationProposalAsResult(DeleteDirectConnectGatewayAssociationProposalOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteInterconnect(DeleteInterconnectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified interconnect. Intended for use by Direct Connect Partners only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DeleteInterconnect(new DeleteInterconnectOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteInterconnect.OvertureServiceDeleteInterconnect,
    });
}
catch (ApiException<DeleteInterconnectError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DeleteInterconnectAsResult(new DeleteInterconnectOperationRequest
{
    XAmzTarget = XAmzTargetDeleteInterconnect.OvertureServiceDeleteInterconnect,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteInterconnectOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DeleteInterconnectOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DeleteInterconnectError](src/AmazonDirectConnect/Errors/DeleteInterconnectError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteInterconnectError&gt;&gt; DeleteInterconnectAsResult(DeleteInterconnectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteLag(DeleteLagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified link aggregation group (LAG). You cannot delete a LAG if it has active virtual interfaces or hosted connections.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DeleteLag(new DeleteLagOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteLag.OvertureServiceDeleteLag,
    });
}
catch (ApiException<DeleteLagError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DeleteLagAsResult(new DeleteLagOperationRequest
{
    XAmzTarget = XAmzTargetDeleteLag.OvertureServiceDeleteLag,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLagOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DeleteLagOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DeleteLagError](src/AmazonDirectConnect/Errors/DeleteLagError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteLagError&gt;&gt; DeleteLagAsResult(DeleteLagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteVirtualInterface(DeleteVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a virtual interface.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DeleteVirtualInterface(new DeleteVirtualInterfaceOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteVirtualInterface.OvertureServiceDeleteVirtualInterface,
    });
}
catch (ApiException<DeleteVirtualInterfaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DeleteVirtualInterfaceAsResult(new DeleteVirtualInterfaceOperationRequest
{
    XAmzTarget = XAmzTargetDeleteVirtualInterface.OvertureServiceDeleteVirtualInterface,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteVirtualInterfaceOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DeleteVirtualInterfaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DeleteVirtualInterfaceError](src/AmazonDirectConnect/Errors/DeleteVirtualInterfaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteVirtualInterfaceError&gt;&gt; DeleteVirtualInterfaceAsResult(DeleteVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeConnectionLoa(DescribeConnectionLoaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deprecated. Use DescribeLoa instead. Gets the LOA-CFA for a connection. The Letter of Authorization - Connecting Facility Assignment (LOA-CFA) is a document that your APN partner or service provider uses when establishing your cross connect to Amazon Web Services at the colocation facility. For more information, see Requesting Cross Connects at Direct Connect Locations in the Direct Connect User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DescribeConnectionLoa(new DescribeConnectionLoaOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeConnectionLoa.OvertureServiceDescribeConnectionLoa,
    });
}
catch (ApiException<DescribeConnectionLoaError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DescribeConnectionLoaAsResult(new DescribeConnectionLoaOperationRequest
{
    XAmzTarget = XAmzTargetDescribeConnectionLoa.OvertureServiceDescribeConnectionLoa,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeConnectionLoaOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeConnectionLoaOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DescribeConnectionLoaError](src/AmazonDirectConnect/Errors/DescribeConnectionLoaError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeConnectionLoaError&gt;&gt; DescribeConnectionLoaAsResult(DescribeConnectionLoaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeConnections(DescribeConnectionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays the specified connection or all connections in this Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DescribeConnections(new DescribeConnectionsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeConnections.OvertureServiceDescribeConnections,
    });
}
catch (ApiException<DescribeConnectionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DescribeConnectionsAsResult(new DescribeConnectionsOperationRequest
{
    XAmzTarget = XAmzTargetDescribeConnections.OvertureServiceDescribeConnections,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeConnectionsOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeConnectionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DescribeConnectionsError](src/AmazonDirectConnect/Errors/DescribeConnectionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeConnectionsError&gt;&gt; DescribeConnectionsAsResult(DescribeConnectionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeConnectionsOnInterconnect(DescribeConnectionsOnInterconnectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deprecated. Use DescribeHostedConnections instead. Lists the connections that have been provisioned on the specified interconnect. Intended for use by Direct Connect Partners only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DescribeConnectionsOnInterconnect(
        new DescribeConnectionsOnInterconnectOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeConnectionsOnInterconnect.OvertureServiceDescribeConnectionsOnInterconnect,
        });
}
catch (ApiException<DescribeConnectionsOnInterconnectError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DescribeConnectionsOnInterconnectAsResult(
    new DescribeConnectionsOnInterconnectOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeConnectionsOnInterconnect.OvertureServiceDescribeConnectionsOnInterconnect,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeConnectionsOnInterconnectOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeConnectionsOnInterconnectOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DescribeConnectionsOnInterconnectError](src/AmazonDirectConnect/Errors/DescribeConnectionsOnInterconnectError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeConnectionsOnInterconnectError&gt;&gt; DescribeConnectionsOnInterconnectAsResult(DescribeConnectionsOnInterconnectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeCustomerMetadata(DescribeCustomerMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get and view a list of customer agreements, along with their signed status and whether the customer is an NNIPartner, NNIPartnerV2, or a nonPartner.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DescribeCustomerMetadata(new DescribeCustomerMetadataRequest
    {
        XAmzTarget = XAmzTargetDescribeCustomerMetadata.OvertureServiceDescribeCustomerMetadata,
    });
}
catch (ApiException<DescribeCustomerMetadataError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DescribeCustomerMetadataAsResult(new DescribeCustomerMetadataRequest
{
    XAmzTarget = XAmzTargetDescribeCustomerMetadata.OvertureServiceDescribeCustomerMetadata,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCustomerMetadataRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeCustomerMetadataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DescribeCustomerMetadataError](src/AmazonDirectConnect/Errors/DescribeCustomerMetadataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeCustomerMetadataError&gt;&gt; DescribeCustomerMetadataAsResult(DescribeCustomerMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDirectConnectGatewayAssociationProposals(DescribeDirectConnectGatewayAssociationProposalsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes one or more association proposals for connection between a virtual private gateway or transit gateway and a Direct Connect gateway.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DescribeDirectConnectGatewayAssociationProposals(
        new DescribeDirectConnectGatewayAssociationProposalsOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeDirectConnectGatewayAssociationProposals.OvertureServiceDescribeDirectConnectGatewayAssociationProposals,
        });
}
catch (ApiException<DescribeDirectConnectGatewayAssociationProposalsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DescribeDirectConnectGatewayAssociationProposalsAsResult(
    new DescribeDirectConnectGatewayAssociationProposalsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeDirectConnectGatewayAssociationProposals.OvertureServiceDescribeDirectConnectGatewayAssociationProposals,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDirectConnectGatewayAssociationProposalsOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeDirectConnectGatewayAssociationProposalsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DescribeDirectConnectGatewayAssociationProposalsError](src/AmazonDirectConnect/Errors/DescribeDirectConnectGatewayAssociationProposalsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDirectConnectGatewayAssociationProposalsError&gt;&gt; DescribeDirectConnectGatewayAssociationProposalsAsResult(DescribeDirectConnectGatewayAssociationProposalsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDirectConnectGatewayAssociations(DescribeDirectConnectGatewayAssociationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the associations between your Direct Connect gateways and virtual private gateways and transit gateways. You must specify one of the following: A Direct Connect gateway The response contains all virtual private gateways and transit gateways associated with the Direct Connect gateway. A virtual private gateway The response contains the Direct Connect gateway. A transit gateway The response contains the Direct Connect gateway. A Direct Connect gateway and a virtual private gateway The response contains the association between the Direct Connect gateway and virtual private gateway. A Direct Connect gateway and a transit gateway The response contains the association between the Direct Connect gateway and transit gateway. A Direct Connect gateway and a virtual private gateway The response contains the association between the Direct Connect gateway and virtual private gateway. A Direct Connect gateway association to a Cloud WAN core network The response contains the Cloud WAN core network ID that the Direct Connect gateway is associated to.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DescribeDirectConnectGatewayAssociations(
        new DescribeDirectConnectGatewayAssociationsOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeDirectConnectGatewayAssociations.OvertureServiceDescribeDirectConnectGatewayAssociations,
        });
}
catch (ApiException<DescribeDirectConnectGatewayAssociationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DescribeDirectConnectGatewayAssociationsAsResult(
    new DescribeDirectConnectGatewayAssociationsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeDirectConnectGatewayAssociations.OvertureServiceDescribeDirectConnectGatewayAssociations,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDirectConnectGatewayAssociationsOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeDirectConnectGatewayAssociationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DescribeDirectConnectGatewayAssociationsError](src/AmazonDirectConnect/Errors/DescribeDirectConnectGatewayAssociationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDirectConnectGatewayAssociationsError&gt;&gt; DescribeDirectConnectGatewayAssociationsAsResult(DescribeDirectConnectGatewayAssociationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDirectConnectGatewayAttachments(DescribeDirectConnectGatewayAttachmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the attachments between your Direct Connect gateways and virtual interfaces. You must specify a Direct Connect gateway, a virtual interface, or both. If you specify a Direct Connect gateway, the response contains all virtual interfaces attached to the Direct Connect gateway. If you specify a virtual interface, the response contains all Direct Connect gateways attached to the virtual interface. If you specify both, the response contains the attachment between the Direct Connect gateway and the virtual interface.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DescribeDirectConnectGatewayAttachments(
        new DescribeDirectConnectGatewayAttachmentsOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeDirectConnectGatewayAttachments.OvertureServiceDescribeDirectConnectGatewayAttachments,
        });
}
catch (ApiException<DescribeDirectConnectGatewayAttachmentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DescribeDirectConnectGatewayAttachmentsAsResult(
    new DescribeDirectConnectGatewayAttachmentsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeDirectConnectGatewayAttachments.OvertureServiceDescribeDirectConnectGatewayAttachments,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDirectConnectGatewayAttachmentsOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeDirectConnectGatewayAttachmentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DescribeDirectConnectGatewayAttachmentsError](src/AmazonDirectConnect/Errors/DescribeDirectConnectGatewayAttachmentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDirectConnectGatewayAttachmentsError&gt;&gt; DescribeDirectConnectGatewayAttachmentsAsResult(DescribeDirectConnectGatewayAttachmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDirectConnectGateways(DescribeDirectConnectGatewaysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all your Direct Connect gateways or only the specified Direct Connect gateway. Deleted Direct Connect gateways are not returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DescribeDirectConnectGateways(new DescribeDirectConnectGatewaysOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeDirectConnectGateways.OvertureServiceDescribeDirectConnectGateways,
    });
}
catch (ApiException<DescribeDirectConnectGatewaysError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DescribeDirectConnectGatewaysAsResult(
    new DescribeDirectConnectGatewaysOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeDirectConnectGateways.OvertureServiceDescribeDirectConnectGateways,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDirectConnectGatewaysOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeDirectConnectGatewaysOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DescribeDirectConnectGatewaysError](src/AmazonDirectConnect/Errors/DescribeDirectConnectGatewaysError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDirectConnectGatewaysError&gt;&gt; DescribeDirectConnectGatewaysAsResult(DescribeDirectConnectGatewaysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeHostedConnections(DescribeHostedConnectionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the hosted connections that have been provisioned on the specified interconnect or link aggregation group (LAG). Intended for use by Direct Connect Partners only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DescribeHostedConnections(new DescribeHostedConnectionsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeHostedConnections.OvertureServiceDescribeHostedConnections,
    });
}
catch (ApiException<DescribeHostedConnectionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DescribeHostedConnectionsAsResult(
    new DescribeHostedConnectionsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeHostedConnections.OvertureServiceDescribeHostedConnections,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeHostedConnectionsOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeHostedConnectionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DescribeHostedConnectionsError](src/AmazonDirectConnect/Errors/DescribeHostedConnectionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeHostedConnectionsError&gt;&gt; DescribeHostedConnectionsAsResult(DescribeHostedConnectionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeInterconnectLoa(DescribeInterconnectLoaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deprecated. Use DescribeLoa instead. Gets the LOA-CFA for the specified interconnect. The Letter of Authorization - Connecting Facility Assignment (LOA-CFA) is a document that is used when establishing your cross connect to Amazon Web Services at the colocation facility. For more information, see Requesting Cross Connects at Direct Connect Locations in the Direct Connect User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DescribeInterconnectLoa(new DescribeInterconnectLoaOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeInterconnectLoa.OvertureServiceDescribeInterconnectLoa,
    });
}
catch (ApiException<DescribeInterconnectLoaError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DescribeInterconnectLoaAsResult(new DescribeInterconnectLoaOperationRequest
{
    XAmzTarget = XAmzTargetDescribeInterconnectLoa.OvertureServiceDescribeInterconnectLoa,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeInterconnectLoaOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeInterconnectLoaOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DescribeInterconnectLoaError](src/AmazonDirectConnect/Errors/DescribeInterconnectLoaError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeInterconnectLoaError&gt;&gt; DescribeInterconnectLoaAsResult(DescribeInterconnectLoaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeInterconnects(DescribeInterconnectsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the interconnects owned by the Amazon Web Services account or only the specified interconnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DescribeInterconnects(new DescribeInterconnectsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeInterconnects.OvertureServiceDescribeInterconnects,
    });
}
catch (ApiException<DescribeInterconnectsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DescribeInterconnectsAsResult(new DescribeInterconnectsOperationRequest
{
    XAmzTarget = XAmzTargetDescribeInterconnects.OvertureServiceDescribeInterconnects,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeInterconnectsOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeInterconnectsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DescribeInterconnectsError](src/AmazonDirectConnect/Errors/DescribeInterconnectsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeInterconnectsError&gt;&gt; DescribeInterconnectsAsResult(DescribeInterconnectsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLags(DescribeLagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes all your link aggregation groups (LAG) or the specified LAG.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DescribeLags(new DescribeLagsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeLags.OvertureServiceDescribeLags,
    });
}
catch (ApiException<DescribeLagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DescribeLagsAsResult(new DescribeLagsOperationRequest
{
    XAmzTarget = XAmzTargetDescribeLags.OvertureServiceDescribeLags,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLagsOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeLagsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DescribeLagsError](src/AmazonDirectConnect/Errors/DescribeLagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeLagsError&gt;&gt; DescribeLagsAsResult(DescribeLagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLoa(DescribeLoaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the LOA-CFA for a connection, interconnect, or link aggregation group (LAG). The Letter of Authorization - Connecting Facility Assignment (LOA-CFA) is a document that is used when establishing your cross connect to Amazon Web Services at the colocation facility. For more information, see Requesting Cross Connects at Direct Connect Locations in the Direct Connect User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DescribeLoa(new DescribeLoaOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeLoa.OvertureServiceDescribeLoa,
    });
}
catch (ApiException<DescribeLoaError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DescribeLoaAsResult(new DescribeLoaOperationRequest
{
    XAmzTarget = XAmzTargetDescribeLoa.OvertureServiceDescribeLoa,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLoaOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeLoaOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DescribeLoaError](src/AmazonDirectConnect/Errors/DescribeLoaError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeLoaError&gt;&gt; DescribeLoaAsResult(DescribeLoaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLocations(DescribeLocationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the Direct Connect locations in the current Amazon Web Services Region. These are the locations that can be selected when calling CreateConnection or CreateInterconnect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DescribeLocations(new DescribeLocationsRequest
    {
        XAmzTarget = XAmzTargetDescribeLocations.OvertureServiceDescribeLocations,
    });
}
catch (ApiException<DescribeLocationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DescribeLocationsAsResult(new DescribeLocationsRequest
{
    XAmzTarget = XAmzTargetDescribeLocations.OvertureServiceDescribeLocations,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLocationsRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeLocationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DescribeLocationsError](src/AmazonDirectConnect/Errors/DescribeLocationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeLocationsError&gt;&gt; DescribeLocationsAsResult(DescribeLocationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeRouterConfiguration(DescribeRouterConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Details about the router.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DescribeRouterConfiguration(new DescribeRouterConfigurationOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeRouterConfiguration.OvertureServiceDescribeRouterConfiguration,
    });
}
catch (ApiException<DescribeRouterConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DescribeRouterConfigurationAsResult(
    new DescribeRouterConfigurationOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeRouterConfiguration.OvertureServiceDescribeRouterConfiguration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeRouterConfigurationOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeRouterConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DescribeRouterConfigurationError](src/AmazonDirectConnect/Errors/DescribeRouterConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeRouterConfigurationError&gt;&gt; DescribeRouterConfigurationAsResult(DescribeRouterConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeTags(DescribeTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the tags associated with the specified Direct Connect resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DescribeTags(new DescribeTagsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeTags.OvertureServiceDescribeTags,
    });
}
catch (ApiException<DescribeTagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DescribeTagsAsResult(new DescribeTagsOperationRequest
{
    XAmzTarget = XAmzTargetDescribeTags.OvertureServiceDescribeTags,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTagsOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeTagsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DescribeTagsError](src/AmazonDirectConnect/Errors/DescribeTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeTagsError&gt;&gt; DescribeTagsAsResult(DescribeTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeVirtualGateways(DescribeVirtualGatewaysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deprecated. Use DescribeVpnGateways instead. See DescribeVPNGateways in the Amazon Elastic Compute Cloud API Reference. Lists the virtual private gateways owned by the Amazon Web Services account. You can create one or more Direct Connect private virtual interfaces linked to a virtual private gateway.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DescribeVirtualGateways(new DescribeVirtualGatewaysRequest
    {
        XAmzTarget = XAmzTargetDescribeVirtualGateways.OvertureServiceDescribeVirtualGateways,
    });
}
catch (ApiException<DescribeVirtualGatewaysError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DescribeVirtualGatewaysAsResult(new DescribeVirtualGatewaysRequest
{
    XAmzTarget = XAmzTargetDescribeVirtualGateways.OvertureServiceDescribeVirtualGateways,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeVirtualGatewaysRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeVirtualGatewaysRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DescribeVirtualGatewaysError](src/AmazonDirectConnect/Errors/DescribeVirtualGatewaysError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeVirtualGatewaysError&gt;&gt; DescribeVirtualGatewaysAsResult(DescribeVirtualGatewaysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeVirtualInterfaces(DescribeVirtualInterfacesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays all virtual interfaces for an Amazon Web Services account. Virtual interfaces deleted fewer than 15 minutes before you make the request are also returned. If you specify a connection ID, only the virtual interfaces associated with the connection are returned. If you specify a virtual interface ID, then only a single virtual interface is returned. A virtual interface (VLAN) transmits the traffic between the Direct Connect location and the customer network. If you're using an asn, the response includes the ASN value in both the asn and asnLong fields. If you're using asnLong, the response returns a value of 0 (zero) for the asn attribute because it exceeds the highest ASN value of 2,147,483,647 that it can support

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DescribeVirtualInterfaces(new DescribeVirtualInterfacesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeVirtualInterfaces.OvertureServiceDescribeVirtualInterfaces,
    });
}
catch (ApiException<DescribeVirtualInterfacesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DescribeVirtualInterfacesAsResult(
    new DescribeVirtualInterfacesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeVirtualInterfaces.OvertureServiceDescribeVirtualInterfaces,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeVirtualInterfacesOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeVirtualInterfacesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DescribeVirtualInterfacesError](src/AmazonDirectConnect/Errors/DescribeVirtualInterfacesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeVirtualInterfacesError&gt;&gt; DescribeVirtualInterfacesAsResult(DescribeVirtualInterfacesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisassociateConnectionFromLag(DisassociateConnectionFromLagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a connection from a link aggregation group (LAG). The connection is interrupted and re-established as a standalone connection (the connection is not deleted; to delete the connection, use the DeleteConnection request). If the LAG has associated virtual interfaces or hosted connections, they remain associated with the LAG. A disassociated connection owned by an Direct Connect Partner is automatically converted to an interconnect. If disassociating the connection would cause the LAG to fall below its setting for minimum number of operational connections, the request fails, except when it's the last member of the LAG. If all connections are disassociated, the LAG continues to exist as an empty LAG with no physical connections.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DisassociateConnectionFromLag(new DisassociateConnectionFromLagOperationRequest
    {
        XAmzTarget = XAmzTargetDisassociateConnectionFromLag.OvertureServiceDisassociateConnectionFromLag,
    });
}
catch (ApiException<DisassociateConnectionFromLagError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DisassociateConnectionFromLagAsResult(
    new DisassociateConnectionFromLagOperationRequest
    {
        XAmzTarget = XAmzTargetDisassociateConnectionFromLag.OvertureServiceDisassociateConnectionFromLag,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateConnectionFromLagOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DisassociateConnectionFromLagOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DisassociateConnectionFromLagError](src/AmazonDirectConnect/Errors/DisassociateConnectionFromLagError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisassociateConnectionFromLagError&gt;&gt; DisassociateConnectionFromLagAsResult(DisassociateConnectionFromLagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisassociateMacSecKey(DisassociateMacSecKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the association between a MAC Security (MACsec) security key and a Direct Connect connection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.DisassociateMacSecKey(new DisassociateMacSecKeyOperationRequest
    {
        XAmzTarget = XAmzTargetDisassociateMacSecKey.OvertureServiceDisassociateMacSecKey,
    });
}
catch (ApiException<DisassociateMacSecKeyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.DisassociateMacSecKeyAsResult(new DisassociateMacSecKeyOperationRequest
{
    XAmzTarget = XAmzTargetDisassociateMacSecKey.OvertureServiceDisassociateMacSecKey,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateMacSecKeyOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/DisassociateMacSecKeyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DisassociateMacSecKeyError](src/AmazonDirectConnect/Errors/DisassociateMacSecKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisassociateMacSecKeyError&gt;&gt; DisassociateMacSecKeyAsResult(DisassociateMacSecKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListVirtualInterfaceTestHistory(ListVirtualInterfaceTestHistoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the virtual interface failover test history.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.ListVirtualInterfaceTestHistory(new ListVirtualInterfaceTestHistoryOperationRequest
    {
        XAmzTarget = XAmzTargetListVirtualInterfaceTestHistory.OvertureServiceListVirtualInterfaceTestHistory,
    });
}
catch (ApiException<ListVirtualInterfaceTestHistoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.ListVirtualInterfaceTestHistoryAsResult(
    new ListVirtualInterfaceTestHistoryOperationRequest
    {
        XAmzTarget = XAmzTargetListVirtualInterfaceTestHistory.OvertureServiceListVirtualInterfaceTestHistory,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVirtualInterfaceTestHistoryOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/ListVirtualInterfaceTestHistoryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[ListVirtualInterfaceTestHistoryError](src/AmazonDirectConnect/Errors/ListVirtualInterfaceTestHistoryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListVirtualInterfaceTestHistoryError&gt;&gt; ListVirtualInterfaceTestHistoryAsResult(ListVirtualInterfaceTestHistoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartBgpFailoverTest(StartBgpFailoverTestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the virtual interface failover test that verifies your configuration meets your resiliency requirements by placing the BGP peering session in the DOWN state. You can then send traffic to verify that there are no outages. You can run the test on public, private, transit, and hosted virtual interfaces. You can use ListVirtualInterfaceTestHistory to view the virtual interface test history. If you need to stop the test before the test interval completes, use StopBgpFailoverTest.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.StartBgpFailoverTest(new StartBgpFailoverTestOperationRequest
    {
        XAmzTarget = XAmzTargetStartBgpFailoverTest.OvertureServiceStartBgpFailoverTest,
    });
}
catch (ApiException<StartBgpFailoverTestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.StartBgpFailoverTestAsResult(new StartBgpFailoverTestOperationRequest
{
    XAmzTarget = XAmzTargetStartBgpFailoverTest.OvertureServiceStartBgpFailoverTest,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartBgpFailoverTestOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/StartBgpFailoverTestOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[StartBgpFailoverTestError](src/AmazonDirectConnect/Errors/StartBgpFailoverTestError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartBgpFailoverTestError&gt;&gt; StartBgpFailoverTestAsResult(StartBgpFailoverTestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopBgpFailoverTest(StopBgpFailoverTestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops the virtual interface failover test.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.StopBgpFailoverTest(new StopBgpFailoverTestOperationRequest
    {
        XAmzTarget = XAmzTargetStopBgpFailoverTest.OvertureServiceStopBgpFailoverTest,
    });
}
catch (ApiException<StopBgpFailoverTestError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.StopBgpFailoverTestAsResult(new StopBgpFailoverTestOperationRequest
{
    XAmzTarget = XAmzTargetStopBgpFailoverTest.OvertureServiceStopBgpFailoverTest,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopBgpFailoverTestOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/StopBgpFailoverTestOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[StopBgpFailoverTestError](src/AmazonDirectConnect/Errors/StopBgpFailoverTestError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StopBgpFailoverTestError&gt;&gt; StopBgpFailoverTestAsResult(StopBgpFailoverTestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds the specified tags to the specified Direct Connect resource. Each resource can have a maximum of 50 tags. Each tag consists of a key and an optional value. If a tag with the same key is already associated with the resource, this action updates its value.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.TagResource(new TagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetTagResource.OvertureServiceTagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.TagResourceAsResult(new TagResourceOperationRequest
{
    XAmzTarget = XAmzTargetTagResource.OvertureServiceTagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonDirectConnect/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more tags from the specified Direct Connect resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.UntagResource(new UntagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetUntagResource.OvertureServiceUntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.UntagResourceAsResult(new UntagResourceOperationRequest
{
    XAmzTarget = XAmzTargetUntagResource.OvertureServiceUntagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonDirectConnect/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateConnection(UpdateConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the Direct Connect connection configuration. You can update the following parameters for a connection: The connection name The connection's MAC Security (MACsec) encryption mode.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.UpdateConnection(new UpdateConnectionOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateConnection.OvertureServiceUpdateConnection,
    });
}
catch (ApiException<UpdateConnectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.UpdateConnectionAsResult(new UpdateConnectionOperationRequest
{
    XAmzTarget = XAmzTargetUpdateConnection.OvertureServiceUpdateConnection,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConnectionOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/UpdateConnectionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[UpdateConnectionError](src/AmazonDirectConnect/Errors/UpdateConnectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateConnectionError&gt;&gt; UpdateConnectionAsResult(UpdateConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateDirectConnectGateway(UpdateDirectConnectGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the name of a current Direct Connect gateway.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.UpdateDirectConnectGateway(new UpdateDirectConnectGatewayOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateDirectConnectGateway.OvertureServiceUpdateDirectConnectGateway,
    });
}
catch (ApiException<UpdateDirectConnectGatewayError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.UpdateDirectConnectGatewayAsResult(
    new UpdateDirectConnectGatewayOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateDirectConnectGateway.OvertureServiceUpdateDirectConnectGateway,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDirectConnectGatewayOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/UpdateDirectConnectGatewayOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[UpdateDirectConnectGatewayError](src/AmazonDirectConnect/Errors/UpdateDirectConnectGatewayError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateDirectConnectGatewayError&gt;&gt; UpdateDirectConnectGatewayAsResult(UpdateDirectConnectGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateDirectConnectGatewayAssociation(UpdateDirectConnectGatewayAssociationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified attributes of the Direct Connect gateway association. Add or remove prefixes from the association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.UpdateDirectConnectGatewayAssociation(
        new UpdateDirectConnectGatewayAssociationOperationRequest
        {
            XAmzTarget = XAmzTargetUpdateDirectConnectGatewayAssociation.OvertureServiceUpdateDirectConnectGatewayAssociation,
        });
}
catch (ApiException<UpdateDirectConnectGatewayAssociationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.UpdateDirectConnectGatewayAssociationAsResult(
    new UpdateDirectConnectGatewayAssociationOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateDirectConnectGatewayAssociation.OvertureServiceUpdateDirectConnectGatewayAssociation,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDirectConnectGatewayAssociationOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/UpdateDirectConnectGatewayAssociationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[UpdateDirectConnectGatewayAssociationError](src/AmazonDirectConnect/Errors/UpdateDirectConnectGatewayAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateDirectConnectGatewayAssociationError&gt;&gt; UpdateDirectConnectGatewayAssociationAsResult(UpdateDirectConnectGatewayAssociationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateLag(UpdateLagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the attributes of the specified link aggregation group (LAG). You can update the following LAG attributes: The name of the LAG. The value for the minimum number of connections that must be operational for the LAG itself to be operational. The LAG's MACsec encryption mode. Amazon Web Services assigns this value to each connection which is part of the LAG. The tags If you adjust the threshold value for the minimum number of operational connections, ensure that the new value does not cause the LAG to fall below the threshold and become non-operational.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.UpdateLag(new UpdateLagOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateLag.OvertureServiceUpdateLag,
    });
}
catch (ApiException<UpdateLagError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.UpdateLagAsResult(new UpdateLagOperationRequest
{
    XAmzTarget = XAmzTargetUpdateLag.OvertureServiceUpdateLag,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLagOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/UpdateLagOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[UpdateLagError](src/AmazonDirectConnect/Errors/UpdateLagError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateLagError&gt;&gt; UpdateLagAsResult(UpdateLagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateVirtualInterfaceAttributes(UpdateVirtualInterfaceAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified attributes of the specified virtual private interface. Setting the MTU of a virtual interface to 8500 (jumbo frames) can cause an update to the underlying physical connection if it wasn't updated to support jumbo frames. Updating the connection disrupts network connectivity for all virtual interfaces associated with the connection for up to 30 seconds. To check whether your connection supports jumbo frames, call DescribeConnections. To check whether your virtual interface supports jumbo frames, call DescribeVirtualInterfaces.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsDirectConnect.UpdateVirtualInterfaceAttributes(new UpdateVirtualInterfaceAttributesOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateVirtualInterfaceAttributes.OvertureServiceUpdateVirtualInterfaceAttributes,
    });
}
catch (ApiException<UpdateVirtualInterfaceAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsDirectConnect.UpdateVirtualInterfaceAttributesAsResult(
    new UpdateVirtualInterfaceAttributesOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateVirtualInterfaceAttributes.OvertureServiceUpdateVirtualInterfaceAttributes,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateVirtualInterfaceAttributesOperationRequest](src/AmazonDirectConnect/Requests/AwsDirectConnect/UpdateVirtualInterfaceAttributesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[UpdateVirtualInterfaceAttributesError](src/AmazonDirectConnect/Errors/UpdateVirtualInterfaceAttributesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateVirtualInterfaceAttributesError&gt;&gt; UpdateVirtualInterfaceAttributesAsResult(UpdateVirtualInterfaceAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonDirectConnect/Api/Operations.cs)

<details>
<summary><code>Task AllocateConnectionOnInterconnect2(AllocateConnectionOnInterconnect2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deprecated. Use AllocateHostedConnection instead. Creates a hosted connection on an interconnect. Allocates a VLAN number and a specified amount of bandwidth for use by a hosted connection on the specified interconnect. Intended for use by Direct Connect Partners only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AllocateConnectionOnInterconnect2(new AllocateConnectionOnInterconnect2Request
    {
        XAmzTarget = XAmzTargetAllocateConnectionOnInterconnect.OvertureServiceAllocateConnectionOnInterconnect,
    });
}
catch (ApiException<AllocateConnectionOnInterconnect2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AllocateConnectionOnInterconnect2AsResult(
    new AllocateConnectionOnInterconnect2Request
    {
        XAmzTarget = XAmzTargetAllocateConnectionOnInterconnect.OvertureServiceAllocateConnectionOnInterconnect,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AllocateConnectionOnInterconnect2Request](src/AmazonDirectConnect/Requests/Operations/AllocateConnectionOnInterconnect2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[AllocateConnectionOnInterconnect2Error](src/AmazonDirectConnect/Errors/AllocateConnectionOnInterconnect2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AllocateConnectionOnInterconnect2Error&gt;&gt; AllocateConnectionOnInterconnect2AsResult(AllocateConnectionOnInterconnect2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AllocateHostedConnection2(AllocateHostedConnection2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a hosted connection on the specified interconnect or a link aggregation group (LAG) of interconnects. Allocates a VLAN number and a specified amount of capacity (bandwidth) for use by a hosted connection on the specified interconnect or LAG of interconnects. Amazon Web Services polices the hosted connection for the specified capacity and the Direct Connect Partner must also police the hosted connection for the specified capacity. Intended for use by Direct Connect Partners only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AllocateHostedConnection2(new AllocateHostedConnection2Request
    {
        XAmzTarget = XAmzTargetAllocateHostedConnection.OvertureServiceAllocateHostedConnection,
    });
}
catch (ApiException<AllocateHostedConnection2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AllocateHostedConnection2AsResult(new AllocateHostedConnection2Request
{
    XAmzTarget = XAmzTargetAllocateHostedConnection.OvertureServiceAllocateHostedConnection,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AllocateHostedConnection2Request](src/AmazonDirectConnect/Requests/Operations/AllocateHostedConnection2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[AllocateHostedConnection2Error](src/AmazonDirectConnect/Errors/AllocateHostedConnection2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AllocateHostedConnection2Error&gt;&gt; AllocateHostedConnection2AsResult(AllocateHostedConnection2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AllocatePrivateVirtualInterface2(AllocatePrivateVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provisions a private virtual interface to be owned by the specified Amazon Web Services account. Virtual interfaces created using this action must be confirmed by the owner using ConfirmPrivateVirtualInterface. Until then, the virtual interface is in the Confirming state and is not available to handle traffic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AllocatePrivateVirtualInterface2(new AllocatePrivateVirtualInterface2Request
    {
        XAmzTarget = XAmzTargetAllocatePrivateVirtualInterface.OvertureServiceAllocatePrivateVirtualInterface,
    });
}
catch (ApiException<AllocatePrivateVirtualInterface2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AllocatePrivateVirtualInterface2AsResult(
    new AllocatePrivateVirtualInterface2Request
    {
        XAmzTarget = XAmzTargetAllocatePrivateVirtualInterface.OvertureServiceAllocatePrivateVirtualInterface,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AllocatePrivateVirtualInterface2Request](src/AmazonDirectConnect/Requests/Operations/AllocatePrivateVirtualInterface2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[AllocatePrivateVirtualInterface2Error](src/AmazonDirectConnect/Errors/AllocatePrivateVirtualInterface2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AllocatePrivateVirtualInterface2Error&gt;&gt; AllocatePrivateVirtualInterface2AsResult(AllocatePrivateVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AllocatePublicVirtualInterface2(AllocatePublicVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provisions a public virtual interface to be owned by the specified Amazon Web Services account. The owner of a connection calls this function to provision a public virtual interface to be owned by the specified Amazon Web Services account. Virtual interfaces created using this function must be confirmed by the owner using ConfirmPublicVirtualInterface. Until this step has been completed, the virtual interface is in the confirming state and is not available to handle traffic. When creating an IPv6 public virtual interface, omit the Amazon address and customer address. IPv6 addresses are automatically assigned from the Amazon pool of IPv6 addresses; you cannot specify custom IPv6 addresses.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AllocatePublicVirtualInterface2(new AllocatePublicVirtualInterface2Request
    {
        XAmzTarget = XAmzTargetAllocatePublicVirtualInterface.OvertureServiceAllocatePublicVirtualInterface,
    });
}
catch (ApiException<AllocatePublicVirtualInterface2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AllocatePublicVirtualInterface2AsResult(new AllocatePublicVirtualInterface2Request
{
    XAmzTarget = XAmzTargetAllocatePublicVirtualInterface.OvertureServiceAllocatePublicVirtualInterface,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AllocatePublicVirtualInterface2Request](src/AmazonDirectConnect/Requests/Operations/AllocatePublicVirtualInterface2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[AllocatePublicVirtualInterface2Error](src/AmazonDirectConnect/Errors/AllocatePublicVirtualInterface2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AllocatePublicVirtualInterface2Error&gt;&gt; AllocatePublicVirtualInterface2AsResult(AllocatePublicVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AllocateTransitVirtualInterface2(AllocateTransitVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provisions a transit virtual interface to be owned by the specified Amazon Web Services account. Use this type of interface to connect a transit gateway to your Direct Connect gateway. The owner of a connection provisions a transit virtual interface to be owned by the specified Amazon Web Services account. After you create a transit virtual interface, it must be confirmed by the owner using ConfirmTransitVirtualInterface. Until this step has been completed, the transit virtual interface is in the requested state and is not available to handle traffic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AllocateTransitVirtualInterface2(new AllocateTransitVirtualInterface2Request
    {
        XAmzTarget = XAmzTargetAllocateTransitVirtualInterface.OvertureServiceAllocateTransitVirtualInterface,
    });
}
catch (ApiException<AllocateTransitVirtualInterface2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AllocateTransitVirtualInterface2AsResult(
    new AllocateTransitVirtualInterface2Request
    {
        XAmzTarget = XAmzTargetAllocateTransitVirtualInterface.OvertureServiceAllocateTransitVirtualInterface,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AllocateTransitVirtualInterface2Request](src/AmazonDirectConnect/Requests/Operations/AllocateTransitVirtualInterface2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[AllocateTransitVirtualInterface2Error](src/AmazonDirectConnect/Errors/AllocateTransitVirtualInterface2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AllocateTransitVirtualInterface2Error&gt;&gt; AllocateTransitVirtualInterface2AsResult(AllocateTransitVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AssociateConnectionsToResiliencyGroup(AssociateConnectionsToResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates one or more connections with the specified resiliency group. This operation is atomic: either all of the specified connections are associated, or the operation fails and no changes are made.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AssociateConnectionsToResiliencyGroup(
        new AssociateConnectionsToResiliencyGroupOperationRequest
        {
            XAmzTarget = XAmzTargetAssociateConnectionsToResiliencyGroup.OvertureServiceAssociateConnectionsToResiliencyGroup,
        });
}
catch (ApiException<AssociateConnectionsToResiliencyGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AssociateConnectionsToResiliencyGroupAsResult(
    new AssociateConnectionsToResiliencyGroupOperationRequest
    {
        XAmzTarget = XAmzTargetAssociateConnectionsToResiliencyGroup.OvertureServiceAssociateConnectionsToResiliencyGroup,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateConnectionsToResiliencyGroupOperationRequest](src/AmazonDirectConnect/Requests/Operations/AssociateConnectionsToResiliencyGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[AssociateConnectionsToResiliencyGroupError](src/AmazonDirectConnect/Errors/AssociateConnectionsToResiliencyGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AssociateConnectionsToResiliencyGroupError&gt;&gt; AssociateConnectionsToResiliencyGroupAsResult(AssociateConnectionsToResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ConfirmConnection2(ConfirmConnection2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Confirms the creation of the specified hosted connection on an interconnect. Upon creation, the hosted connection is initially in the Ordering state, and remains in this state until the owner confirms creation of the hosted connection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ConfirmConnection2(new ConfirmConnection2Request
    {
        XAmzTarget = XAmzTargetConfirmConnection.OvertureServiceConfirmConnection,
    });
}
catch (ApiException<ConfirmConnection2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ConfirmConnection2AsResult(new ConfirmConnection2Request
{
    XAmzTarget = XAmzTargetConfirmConnection.OvertureServiceConfirmConnection,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfirmConnection2Request](src/AmazonDirectConnect/Requests/Operations/ConfirmConnection2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[ConfirmConnection2Error](src/AmazonDirectConnect/Errors/ConfirmConnection2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ConfirmConnection2Error&gt;&gt; ConfirmConnection2AsResult(ConfirmConnection2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ConfirmCustomerAgreement2(ConfirmCustomerAgreement2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The confirmation of the terms of agreement when creating the connection/link aggregation group (LAG).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ConfirmCustomerAgreement2(new ConfirmCustomerAgreement2Request
    {
        XAmzTarget = XAmzTargetConfirmCustomerAgreement.OvertureServiceConfirmCustomerAgreement,
    });
}
catch (ApiException<ConfirmCustomerAgreement2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ConfirmCustomerAgreement2AsResult(new ConfirmCustomerAgreement2Request
{
    XAmzTarget = XAmzTargetConfirmCustomerAgreement.OvertureServiceConfirmCustomerAgreement,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfirmCustomerAgreement2Request](src/AmazonDirectConnect/Requests/Operations/ConfirmCustomerAgreement2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[ConfirmCustomerAgreement2Error](src/AmazonDirectConnect/Errors/ConfirmCustomerAgreement2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ConfirmCustomerAgreement2Error&gt;&gt; ConfirmCustomerAgreement2AsResult(ConfirmCustomerAgreement2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ConfirmPrivateVirtualInterface2(ConfirmPrivateVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accepts ownership of a private virtual interface created by another Amazon Web Services account. After the virtual interface owner makes this call, the virtual interface is created and attached to the specified virtual private gateway or Direct Connect gateway, and is made available to handle traffic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ConfirmPrivateVirtualInterface2(new ConfirmPrivateVirtualInterface2Request
    {
        XAmzTarget = XAmzTargetConfirmPrivateVirtualInterface.OvertureServiceConfirmPrivateVirtualInterface,
    });
}
catch (ApiException<ConfirmPrivateVirtualInterface2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ConfirmPrivateVirtualInterface2AsResult(new ConfirmPrivateVirtualInterface2Request
{
    XAmzTarget = XAmzTargetConfirmPrivateVirtualInterface.OvertureServiceConfirmPrivateVirtualInterface,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfirmPrivateVirtualInterface2Request](src/AmazonDirectConnect/Requests/Operations/ConfirmPrivateVirtualInterface2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[ConfirmPrivateVirtualInterface2Error](src/AmazonDirectConnect/Errors/ConfirmPrivateVirtualInterface2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ConfirmPrivateVirtualInterface2Error&gt;&gt; ConfirmPrivateVirtualInterface2AsResult(ConfirmPrivateVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ConfirmPublicVirtualInterface2(ConfirmPublicVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accepts ownership of a public virtual interface created by another Amazon Web Services account. After the virtual interface owner makes this call, the specified virtual interface is created and made available to handle traffic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ConfirmPublicVirtualInterface2(new ConfirmPublicVirtualInterface2Request
    {
        XAmzTarget = XAmzTargetConfirmPublicVirtualInterface.OvertureServiceConfirmPublicVirtualInterface,
    });
}
catch (ApiException<ConfirmPublicVirtualInterface2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ConfirmPublicVirtualInterface2AsResult(new ConfirmPublicVirtualInterface2Request
{
    XAmzTarget = XAmzTargetConfirmPublicVirtualInterface.OvertureServiceConfirmPublicVirtualInterface,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfirmPublicVirtualInterface2Request](src/AmazonDirectConnect/Requests/Operations/ConfirmPublicVirtualInterface2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[ConfirmPublicVirtualInterface2Error](src/AmazonDirectConnect/Errors/ConfirmPublicVirtualInterface2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ConfirmPublicVirtualInterface2Error&gt;&gt; ConfirmPublicVirtualInterface2AsResult(ConfirmPublicVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ConfirmTransitVirtualInterface2(ConfirmTransitVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accepts ownership of a transit virtual interface created by another Amazon Web Services account. After the owner of the transit virtual interface makes this call, the specified transit virtual interface is created and made available to handle traffic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ConfirmTransitVirtualInterface2(new ConfirmTransitVirtualInterface2Request
    {
        XAmzTarget = XAmzTargetConfirmTransitVirtualInterface.OvertureServiceConfirmTransitVirtualInterface,
    });
}
catch (ApiException<ConfirmTransitVirtualInterface2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ConfirmTransitVirtualInterface2AsResult(new ConfirmTransitVirtualInterface2Request
{
    XAmzTarget = XAmzTargetConfirmTransitVirtualInterface.OvertureServiceConfirmTransitVirtualInterface,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfirmTransitVirtualInterface2Request](src/AmazonDirectConnect/Requests/Operations/ConfirmTransitVirtualInterface2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[ConfirmTransitVirtualInterface2Error](src/AmazonDirectConnect/Errors/ConfirmTransitVirtualInterface2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ConfirmTransitVirtualInterface2Error&gt;&gt; ConfirmTransitVirtualInterface2AsResult(ConfirmTransitVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisassociateConnectionsFromResiliencyGroup(DisassociateConnectionsFromResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates one or more connections from the specified resiliency group. This operation is atomic: either all of the specified connections are disassociated, or the operation fails and no changes are made.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DisassociateConnectionsFromResiliencyGroup(
        new DisassociateConnectionsFromResiliencyGroupOperationRequest
        {
            XAmzTarget = XAmzTargetDisassociateConnectionsFromResiliencyGroup.OvertureServiceDisassociateConnectionsFromResiliencyGroup,
        });
}
catch (ApiException<DisassociateConnectionsFromResiliencyGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DisassociateConnectionsFromResiliencyGroupAsResult(
    new DisassociateConnectionsFromResiliencyGroupOperationRequest
    {
        XAmzTarget = XAmzTargetDisassociateConnectionsFromResiliencyGroup.OvertureServiceDisassociateConnectionsFromResiliencyGroup,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateConnectionsFromResiliencyGroupOperationRequest](src/AmazonDirectConnect/Requests/Operations/DisassociateConnectionsFromResiliencyGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DisassociateConnectionsFromResiliencyGroupError](src/AmazonDirectConnect/Errors/DisassociateConnectionsFromResiliencyGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisassociateConnectionsFromResiliencyGroupError&gt;&gt; DisassociateConnectionsFromResiliencyGroupAsResult(DisassociateConnectionsFromResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListResiliencyGroupAssociations(ListResiliencyGroupAssociationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the connection associations for the specified resiliency group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListResiliencyGroupAssociations(new ListResiliencyGroupAssociationsOperationRequest
    {
        XAmzTarget = XAmzTargetListResiliencyGroupAssociations.OvertureServiceListResiliencyGroupAssociations,
    });
}
catch (ApiException<ListResiliencyGroupAssociationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListResiliencyGroupAssociationsAsResult(
    new ListResiliencyGroupAssociationsOperationRequest
    {
        XAmzTarget = XAmzTargetListResiliencyGroupAssociations.OvertureServiceListResiliencyGroupAssociations,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListResiliencyGroupAssociationsOperationRequest](src/AmazonDirectConnect/Requests/Operations/ListResiliencyGroupAssociationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[ListResiliencyGroupAssociationsError](src/AmazonDirectConnect/Errors/ListResiliencyGroupAssociationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListResiliencyGroupAssociationsError&gt;&gt; ListResiliencyGroupAssociationsAsResult(ListResiliencyGroupAssociationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListVirtualInterfaceRoutes(ListVirtualInterfaceRoutesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the routes for the specified virtual interface. Use the routeDirection filter to control which routes are returned: accepted: routes received from the customer network over the virtual interface. advertised: routes advertised to the customer network over the virtual interface.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListVirtualInterfaceRoutes(new ListVirtualInterfaceRoutesOperationRequest
    {
        XAmzTarget = XAmzTargetListVirtualInterfaceRoutes.OvertureServiceListVirtualInterfaceRoutes,
    });
}
catch (ApiException<ListVirtualInterfaceRoutesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListVirtualInterfaceRoutesAsResult(new ListVirtualInterfaceRoutesOperationRequest
{
    XAmzTarget = XAmzTargetListVirtualInterfaceRoutes.OvertureServiceListVirtualInterfaceRoutes,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVirtualInterfaceRoutesOperationRequest](src/AmazonDirectConnect/Requests/Operations/ListVirtualInterfaceRoutesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[ListVirtualInterfaceRoutesError](src/AmazonDirectConnect/Errors/ListVirtualInterfaceRoutesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListVirtualInterfaceRoutesError&gt;&gt; ListVirtualInterfaceRoutesAsResult(ListVirtualInterfaceRoutesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateConnectionsBillingMode(UpdateConnectionsBillingModeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the billing mode for the specified Direct Connect connections. You can update the billing mode for up to 200 connections in a single request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateConnectionsBillingMode(new UpdateConnectionsBillingModeOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateConnectionsBillingMode.OvertureServiceUpdateConnectionsBillingMode,
    });
}
catch (ApiException<UpdateConnectionsBillingModeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateConnectionsBillingModeAsResult(
    new UpdateConnectionsBillingModeOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateConnectionsBillingMode.OvertureServiceUpdateConnectionsBillingMode,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConnectionsBillingModeOperationRequest](src/AmazonDirectConnect/Requests/Operations/UpdateConnectionsBillingModeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[UpdateConnectionsBillingModeError](src/AmazonDirectConnect/Errors/UpdateConnectionsBillingModeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateConnectionsBillingModeError&gt;&gt; UpdateConnectionsBillingModeAsResult(UpdateConnectionsBillingModeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ResiliencyGroupApi

> Source: [ResiliencyGroupApi](src/AmazonDirectConnect/Api/ResiliencyGroupApi.cs)

<details>
<summary><code>Task CreateResiliencyGroup(CreateResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a resiliency group. A resiliency group lets you group Direct Connect connections together and manage them as a single unit to meet a target resiliency model.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResiliencyGroupApi.CreateResiliencyGroup(new CreateResiliencyGroupOperationRequest
    {
        XAmzTarget = XAmzTargetAwsDirectConnectResiliencyGroupApi.OvertureServiceCreateResiliencyGroup,
    });
}
catch (ApiException<CreateResiliencyGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResiliencyGroupApi.CreateResiliencyGroupAsResult(new CreateResiliencyGroupOperationRequest
{
    XAmzTarget = XAmzTargetAwsDirectConnectResiliencyGroupApi.OvertureServiceCreateResiliencyGroup,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateResiliencyGroupOperationRequest](src/AmazonDirectConnect/Requests/ResiliencyGroupApi/CreateResiliencyGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[CreateResiliencyGroupError](src/AmazonDirectConnect/Errors/CreateResiliencyGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateResiliencyGroupError&gt;&gt; CreateResiliencyGroupAsResult(CreateResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteResiliencyGroup(DeleteResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified resiliency group. Deletion is asynchronous: the resiliency group transitions through the deleting state before it reaches the deleted state. The response returns the resiliency group so you can observe its current state without a subsequent GetResiliencyGroup call.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResiliencyGroupApi.DeleteResiliencyGroup(new DeleteResiliencyGroupOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteResiliencyGroup.OvertureServiceDeleteResiliencyGroup,
    });
}
catch (ApiException<DeleteResiliencyGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResiliencyGroupApi.DeleteResiliencyGroupAsResult(new DeleteResiliencyGroupOperationRequest
{
    XAmzTarget = XAmzTargetDeleteResiliencyGroup.OvertureServiceDeleteResiliencyGroup,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteResiliencyGroupOperationRequest](src/AmazonDirectConnect/Requests/ResiliencyGroupApi/DeleteResiliencyGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[DeleteResiliencyGroupError](src/AmazonDirectConnect/Errors/DeleteResiliencyGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteResiliencyGroupError&gt;&gt; DeleteResiliencyGroupAsResult(DeleteResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetResiliencyGroup(GetResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified resiliency group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResiliencyGroupApi.GetResiliencyGroup(new GetResiliencyGroupOperationRequest
    {
        XAmzTarget = XAmzTargetGetResiliencyGroup.OvertureServiceGetResiliencyGroup,
    });
}
catch (ApiException<GetResiliencyGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResiliencyGroupApi.GetResiliencyGroupAsResult(new GetResiliencyGroupOperationRequest
{
    XAmzTarget = XAmzTargetGetResiliencyGroup.OvertureServiceGetResiliencyGroup,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResiliencyGroupOperationRequest](src/AmazonDirectConnect/Requests/ResiliencyGroupApi/GetResiliencyGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[GetResiliencyGroupError](src/AmazonDirectConnect/Errors/GetResiliencyGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetResiliencyGroupError&gt;&gt; GetResiliencyGroupAsResult(GetResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListResiliencyGroups(ListResiliencyGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the resiliency groups owned by your Amazon Web Services account in the current Amazon Web Services Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResiliencyGroupApi.ListResiliencyGroups(new ListResiliencyGroupsOperationRequest
    {
        XAmzTarget = XAmzTargetListResiliencyGroups.OvertureServiceListResiliencyGroups,
    });
}
catch (ApiException<ListResiliencyGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResiliencyGroupApi.ListResiliencyGroupsAsResult(new ListResiliencyGroupsOperationRequest
{
    XAmzTarget = XAmzTargetListResiliencyGroups.OvertureServiceListResiliencyGroups,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListResiliencyGroupsOperationRequest](src/AmazonDirectConnect/Requests/ResiliencyGroupApi/ListResiliencyGroupsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[ListResiliencyGroupsError](src/AmazonDirectConnect/Errors/ListResiliencyGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListResiliencyGroupsError&gt;&gt; ListResiliencyGroupsAsResult(ListResiliencyGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateResiliencyGroup(UpdateResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the name of the specified resiliency group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResiliencyGroupApi.UpdateResiliencyGroup(new UpdateResiliencyGroupOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateResiliencyGroup.OvertureServiceUpdateResiliencyGroup,
    });
}
catch (ApiException<UpdateResiliencyGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResiliencyGroupApi.UpdateResiliencyGroupAsResult(new UpdateResiliencyGroupOperationRequest
{
    XAmzTarget = XAmzTargetUpdateResiliencyGroup.OvertureServiceUpdateResiliencyGroup,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateResiliencyGroupOperationRequest](src/AmazonDirectConnect/Requests/ResiliencyGroupApi/UpdateResiliencyGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDirectConnect/Core/Exceptions/ApiException.cs)&lt;[UpdateResiliencyGroupError](src/AmazonDirectConnect/Errors/UpdateResiliencyGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateResiliencyGroupError&gt;&gt; UpdateResiliencyGroupAsResult(UpdateResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

