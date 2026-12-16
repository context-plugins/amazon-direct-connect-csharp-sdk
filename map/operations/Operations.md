<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonDirectConnect/Api/Operations.cs` · 15 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AllocateConnectionOnInterconnect2

- **Auth**: `options.Sigv4`
- **Signature**: `AllocateConnectionOnInterconnect2(AllocateConnectionOnInterconnect2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AllocateConnectionOnInterconnect2Error>> AllocateConnectionOnInterconnect2AsResult(AllocateConnectionOnInterconnect2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AllocateConnectionOnInterconnect2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AllocateConnectionOnInterconnect2Request` | `src/AmazonDirectConnect/Requests/Operations/AllocateConnectionOnInterconnect2Request.cs` |
| `XAmzTargetAllocateConnectionOnInterconnect` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetAllocateConnectionOnInterconnect.cs` |
| `AllocateConnectionOnInterconnect2Error` | `src/AmazonDirectConnect/Errors/AllocateConnectionOnInterconnect2Error.cs` |

### AllocateHostedConnection2

- **Auth**: `options.Sigv4`
- **Signature**: `AllocateHostedConnection2(AllocateHostedConnection2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AllocateHostedConnection2Error>> AllocateHostedConnection2AsResult(AllocateHostedConnection2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AllocateHostedConnection2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AllocateHostedConnection2Request` | `src/AmazonDirectConnect/Requests/Operations/AllocateHostedConnection2Request.cs` |
| `XAmzTargetAllocateHostedConnection` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetAllocateHostedConnection.cs` |
| `AllocateHostedConnection2Error` | `src/AmazonDirectConnect/Errors/AllocateHostedConnection2Error.cs` |

### AllocatePrivateVirtualInterface2

- **Auth**: `options.Sigv4`
- **Signature**: `AllocatePrivateVirtualInterface2(AllocatePrivateVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AllocatePrivateVirtualInterface2Error>> AllocatePrivateVirtualInterface2AsResult(AllocatePrivateVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AllocatePrivateVirtualInterface2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AllocatePrivateVirtualInterface2Request` | `src/AmazonDirectConnect/Requests/Operations/AllocatePrivateVirtualInterface2Request.cs` |
| `XAmzTargetAllocatePrivateVirtualInterface` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetAllocatePrivateVirtualInterface.cs` |
| `AllocatePrivateVirtualInterface2Error` | `src/AmazonDirectConnect/Errors/AllocatePrivateVirtualInterface2Error.cs` |

### AllocatePublicVirtualInterface2

- **Auth**: `options.Sigv4`
- **Signature**: `AllocatePublicVirtualInterface2(AllocatePublicVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AllocatePublicVirtualInterface2Error>> AllocatePublicVirtualInterface2AsResult(AllocatePublicVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AllocatePublicVirtualInterface2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AllocatePublicVirtualInterface2Request` | `src/AmazonDirectConnect/Requests/Operations/AllocatePublicVirtualInterface2Request.cs` |
| `XAmzTargetAllocatePublicVirtualInterface` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetAllocatePublicVirtualInterface.cs` |
| `AllocatePublicVirtualInterface2Error` | `src/AmazonDirectConnect/Errors/AllocatePublicVirtualInterface2Error.cs` |

### AllocateTransitVirtualInterface2

- **Auth**: `options.Sigv4`
- **Signature**: `AllocateTransitVirtualInterface2(AllocateTransitVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AllocateTransitVirtualInterface2Error>> AllocateTransitVirtualInterface2AsResult(AllocateTransitVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AllocateTransitVirtualInterface2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AllocateTransitVirtualInterface2Request` | `src/AmazonDirectConnect/Requests/Operations/AllocateTransitVirtualInterface2Request.cs` |
| `XAmzTargetAllocateTransitVirtualInterface` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetAllocateTransitVirtualInterface.cs` |
| `AllocateTransitVirtualInterface2Error` | `src/AmazonDirectConnect/Errors/AllocateTransitVirtualInterface2Error.cs` |

### AssociateConnectionsToResiliencyGroup

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateConnectionsToResiliencyGroup(AssociateConnectionsToResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AssociateConnectionsToResiliencyGroupError>> AssociateConnectionsToResiliencyGroupAsResult(AssociateConnectionsToResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateConnectionsToResiliencyGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateConnectionsToResiliencyGroupOperationRequest` | `src/AmazonDirectConnect/Requests/Operations/AssociateConnectionsToResiliencyGroupOperationRequest.cs` |
| `XAmzTargetAssociateConnectionsToResiliencyGroup` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetAssociateConnectionsToResiliencyGroup.cs` |
| `AssociateConnectionsToResiliencyGroupError` | `src/AmazonDirectConnect/Errors/AssociateConnectionsToResiliencyGroupError.cs` |

### ConfirmConnection2

- **Auth**: `options.Sigv4`
- **Signature**: `ConfirmConnection2(ConfirmConnection2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ConfirmConnection2Error>> ConfirmConnection2AsResult(ConfirmConnection2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ConfirmConnection2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmConnection2Request` | `src/AmazonDirectConnect/Requests/Operations/ConfirmConnection2Request.cs` |
| `XAmzTargetConfirmConnection` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetConfirmConnection.cs` |
| `ConfirmConnection2Error` | `src/AmazonDirectConnect/Errors/ConfirmConnection2Error.cs` |

### ConfirmCustomerAgreement2

- **Auth**: `options.Sigv4`
- **Signature**: `ConfirmCustomerAgreement2(ConfirmCustomerAgreement2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ConfirmCustomerAgreement2Error>> ConfirmCustomerAgreement2AsResult(ConfirmCustomerAgreement2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ConfirmCustomerAgreement2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmCustomerAgreement2Request` | `src/AmazonDirectConnect/Requests/Operations/ConfirmCustomerAgreement2Request.cs` |
| `XAmzTargetConfirmCustomerAgreement` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetConfirmCustomerAgreement.cs` |
| `ConfirmCustomerAgreement2Error` | `src/AmazonDirectConnect/Errors/ConfirmCustomerAgreement2Error.cs` |

### ConfirmPrivateVirtualInterface2

- **Auth**: `options.Sigv4`
- **Signature**: `ConfirmPrivateVirtualInterface2(ConfirmPrivateVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ConfirmPrivateVirtualInterface2Error>> ConfirmPrivateVirtualInterface2AsResult(ConfirmPrivateVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ConfirmPrivateVirtualInterface2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmPrivateVirtualInterface2Request` | `src/AmazonDirectConnect/Requests/Operations/ConfirmPrivateVirtualInterface2Request.cs` |
| `XAmzTargetConfirmPrivateVirtualInterface` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetConfirmPrivateVirtualInterface.cs` |
| `ConfirmPrivateVirtualInterface2Error` | `src/AmazonDirectConnect/Errors/ConfirmPrivateVirtualInterface2Error.cs` |

### ConfirmPublicVirtualInterface2

- **Auth**: `options.Sigv4`
- **Signature**: `ConfirmPublicVirtualInterface2(ConfirmPublicVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ConfirmPublicVirtualInterface2Error>> ConfirmPublicVirtualInterface2AsResult(ConfirmPublicVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ConfirmPublicVirtualInterface2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmPublicVirtualInterface2Request` | `src/AmazonDirectConnect/Requests/Operations/ConfirmPublicVirtualInterface2Request.cs` |
| `XAmzTargetConfirmPublicVirtualInterface` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetConfirmPublicVirtualInterface.cs` |
| `ConfirmPublicVirtualInterface2Error` | `src/AmazonDirectConnect/Errors/ConfirmPublicVirtualInterface2Error.cs` |

### ConfirmTransitVirtualInterface2

- **Auth**: `options.Sigv4`
- **Signature**: `ConfirmTransitVirtualInterface2(ConfirmTransitVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ConfirmTransitVirtualInterface2Error>> ConfirmTransitVirtualInterface2AsResult(ConfirmTransitVirtualInterface2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ConfirmTransitVirtualInterface2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmTransitVirtualInterface2Request` | `src/AmazonDirectConnect/Requests/Operations/ConfirmTransitVirtualInterface2Request.cs` |
| `XAmzTargetConfirmTransitVirtualInterface` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetConfirmTransitVirtualInterface.cs` |
| `ConfirmTransitVirtualInterface2Error` | `src/AmazonDirectConnect/Errors/ConfirmTransitVirtualInterface2Error.cs` |

### DisassociateConnectionsFromResiliencyGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateConnectionsFromResiliencyGroup(DisassociateConnectionsFromResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisassociateConnectionsFromResiliencyGroupError>> DisassociateConnectionsFromResiliencyGroupAsResult(DisassociateConnectionsFromResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateConnectionsFromResiliencyGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateConnectionsFromResiliencyGroupOperationRequest` | `src/AmazonDirectConnect/Requests/Operations/DisassociateConnectionsFromResiliencyGroupOperationRequest.cs` |
| `XAmzTargetDisassociateConnectionsFromResiliencyGroup` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDisassociateConnectionsFromResiliencyGroup.cs` |
| `DisassociateConnectionsFromResiliencyGroupError` | `src/AmazonDirectConnect/Errors/DisassociateConnectionsFromResiliencyGroupError.cs` |

### ListResiliencyGroupAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `ListResiliencyGroupAssociations(ListResiliencyGroupAssociationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListResiliencyGroupAssociationsError>> ListResiliencyGroupAssociationsAsResult(ListResiliencyGroupAssociationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListResiliencyGroupAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListResiliencyGroupAssociationsOperationRequest` | `src/AmazonDirectConnect/Requests/Operations/ListResiliencyGroupAssociationsOperationRequest.cs` |
| `XAmzTargetListResiliencyGroupAssociations` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetListResiliencyGroupAssociations.cs` |
| `ListResiliencyGroupAssociationsError` | `src/AmazonDirectConnect/Errors/ListResiliencyGroupAssociationsError.cs` |

### ListVirtualInterfaceRoutes

- **Auth**: `options.Sigv4`
- **Signature**: `ListVirtualInterfaceRoutes(ListVirtualInterfaceRoutesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListVirtualInterfaceRoutesError>> ListVirtualInterfaceRoutesAsResult(ListVirtualInterfaceRoutesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListVirtualInterfaceRoutesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListVirtualInterfaceRoutesOperationRequest` | `src/AmazonDirectConnect/Requests/Operations/ListVirtualInterfaceRoutesOperationRequest.cs` |
| `XAmzTargetListVirtualInterfaceRoutes` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetListVirtualInterfaceRoutes.cs` |
| `ListVirtualInterfaceRoutesError` | `src/AmazonDirectConnect/Errors/ListVirtualInterfaceRoutesError.cs` |

### UpdateConnectionsBillingMode

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConnectionsBillingMode(UpdateConnectionsBillingModeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateConnectionsBillingModeError>> UpdateConnectionsBillingModeAsResult(UpdateConnectionsBillingModeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateConnectionsBillingModeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConnectionsBillingModeOperationRequest` | `src/AmazonDirectConnect/Requests/Operations/UpdateConnectionsBillingModeOperationRequest.cs` |
| `XAmzTargetUpdateConnectionsBillingMode` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetUpdateConnectionsBillingMode.cs` |
| `UpdateConnectionsBillingModeError` | `src/AmazonDirectConnect/Errors/UpdateConnectionsBillingModeError.cs` |

