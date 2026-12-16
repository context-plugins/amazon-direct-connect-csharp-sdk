<!-- Generated file — do not edit; regenerated with the SDK. -->

# AwsDirectConnect — operations

Accessor: `client.AwsDirectConnect` · Source: `src/AmazonDirectConnect/Api/AwsDirectConnect.cs` · 63 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcceptDirectConnectGatewayAssociationProposal

- **Auth**: `options.Sigv4`
- **Signature**: `AcceptDirectConnectGatewayAssociationProposal(AcceptDirectConnectGatewayAssociationProposalOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AcceptDirectConnectGatewayAssociationProposalError>> AcceptDirectConnectGatewayAssociationProposalAsResult(AcceptDirectConnectGatewayAssociationProposalOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AcceptDirectConnectGatewayAssociationProposalError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcceptDirectConnectGatewayAssociationProposalOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/AcceptDirectConnectGatewayAssociationProposalOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonDirectConnect/Models/Enums/XAmzTarget.cs` |
| `AcceptDirectConnectGatewayAssociationProposalError` | `src/AmazonDirectConnect/Errors/AcceptDirectConnectGatewayAssociationProposalError.cs` |

### AllocateConnectionOnInterconnect

- **Auth**: `options.Sigv4`
- **Signature**: `AllocateConnectionOnInterconnect(AllocateConnectionOnInterconnectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AllocateConnectionOnInterconnectError>> AllocateConnectionOnInterconnectAsResult(AllocateConnectionOnInterconnectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AllocateConnectionOnInterconnectError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AllocateConnectionOnInterconnectOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/AllocateConnectionOnInterconnectOperationRequest.cs` |
| `XAmzTargetAllocateConnectionOnInterconnect` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetAllocateConnectionOnInterconnect.cs` |
| `AllocateConnectionOnInterconnectError` | `src/AmazonDirectConnect/Errors/AllocateConnectionOnInterconnectError.cs` |

### AllocateHostedConnection

- **Auth**: `options.Sigv4`
- **Signature**: `AllocateHostedConnection(AllocateHostedConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AllocateHostedConnectionError>> AllocateHostedConnectionAsResult(AllocateHostedConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AllocateHostedConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AllocateHostedConnectionOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/AllocateHostedConnectionOperationRequest.cs` |
| `XAmzTargetAllocateHostedConnection` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetAllocateHostedConnection.cs` |
| `AllocateHostedConnectionError` | `src/AmazonDirectConnect/Errors/AllocateHostedConnectionError.cs` |

### AllocatePrivateVirtualInterface

- **Auth**: `options.Sigv4`
- **Signature**: `AllocatePrivateVirtualInterface(AllocatePrivateVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AllocatePrivateVirtualInterfaceError>> AllocatePrivateVirtualInterfaceAsResult(AllocatePrivateVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AllocatePrivateVirtualInterfaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AllocatePrivateVirtualInterfaceOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/AllocatePrivateVirtualInterfaceOperationRequest.cs` |
| `XAmzTargetAllocatePrivateVirtualInterface` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetAllocatePrivateVirtualInterface.cs` |
| `AllocatePrivateVirtualInterfaceError` | `src/AmazonDirectConnect/Errors/AllocatePrivateVirtualInterfaceError.cs` |

### AllocatePublicVirtualInterface

- **Auth**: `options.Sigv4`
- **Signature**: `AllocatePublicVirtualInterface(AllocatePublicVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AllocatePublicVirtualInterfaceError>> AllocatePublicVirtualInterfaceAsResult(AllocatePublicVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AllocatePublicVirtualInterfaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AllocatePublicVirtualInterfaceOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/AllocatePublicVirtualInterfaceOperationRequest.cs` |
| `XAmzTargetAllocatePublicVirtualInterface` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetAllocatePublicVirtualInterface.cs` |
| `AllocatePublicVirtualInterfaceError` | `src/AmazonDirectConnect/Errors/AllocatePublicVirtualInterfaceError.cs` |

### AllocateTransitVirtualInterface

- **Auth**: `options.Sigv4`
- **Signature**: `AllocateTransitVirtualInterface(AllocateTransitVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AllocateTransitVirtualInterfaceError>> AllocateTransitVirtualInterfaceAsResult(AllocateTransitVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AllocateTransitVirtualInterfaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AllocateTransitVirtualInterfaceOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/AllocateTransitVirtualInterfaceOperationRequest.cs` |
| `XAmzTargetAllocateTransitVirtualInterface` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetAllocateTransitVirtualInterface.cs` |
| `AllocateTransitVirtualInterfaceError` | `src/AmazonDirectConnect/Errors/AllocateTransitVirtualInterfaceError.cs` |

### AssociateConnectionWithLag

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateConnectionWithLag(AssociateConnectionWithLagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AssociateConnectionWithLagError>> AssociateConnectionWithLagAsResult(AssociateConnectionWithLagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateConnectionWithLagError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateConnectionWithLagOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/AssociateConnectionWithLagOperationRequest.cs` |
| `XAmzTargetAssociateConnectionWithLag` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetAssociateConnectionWithLag.cs` |
| `AssociateConnectionWithLagError` | `src/AmazonDirectConnect/Errors/AssociateConnectionWithLagError.cs` |

### AssociateHostedConnection

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateHostedConnection(AssociateHostedConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AssociateHostedConnectionError>> AssociateHostedConnectionAsResult(AssociateHostedConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateHostedConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateHostedConnectionOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/AssociateHostedConnectionOperationRequest.cs` |
| `XAmzTargetAssociateHostedConnection` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetAssociateHostedConnection.cs` |
| `AssociateHostedConnectionError` | `src/AmazonDirectConnect/Errors/AssociateHostedConnectionError.cs` |

### AssociateMacSecKey

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateMacSecKey(AssociateMacSecKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AssociateMacSecKeyError>> AssociateMacSecKeyAsResult(AssociateMacSecKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateMacSecKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateMacSecKeyOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/AssociateMacSecKeyOperationRequest.cs` |
| `XAmzTargetAssociateMacSecKey` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetAssociateMacSecKey.cs` |
| `AssociateMacSecKeyError` | `src/AmazonDirectConnect/Errors/AssociateMacSecKeyError.cs` |

### AssociateVirtualInterface

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateVirtualInterface(AssociateVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AssociateVirtualInterfaceError>> AssociateVirtualInterfaceAsResult(AssociateVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateVirtualInterfaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateVirtualInterfaceOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/AssociateVirtualInterfaceOperationRequest.cs` |
| `XAmzTargetAssociateVirtualInterface` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetAssociateVirtualInterface.cs` |
| `AssociateVirtualInterfaceError` | `src/AmazonDirectConnect/Errors/AssociateVirtualInterfaceError.cs` |

### ConfirmConnection

- **Auth**: `options.Sigv4`
- **Signature**: `ConfirmConnection(ConfirmConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ConfirmConnectionError>> ConfirmConnectionAsResult(ConfirmConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ConfirmConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmConnectionOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/ConfirmConnectionOperationRequest.cs` |
| `XAmzTargetConfirmConnection` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetConfirmConnection.cs` |
| `ConfirmConnectionError` | `src/AmazonDirectConnect/Errors/ConfirmConnectionError.cs` |

### ConfirmCustomerAgreement

- **Auth**: `options.Sigv4`
- **Signature**: `ConfirmCustomerAgreement(ConfirmCustomerAgreementOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ConfirmCustomerAgreementError>> ConfirmCustomerAgreementAsResult(ConfirmCustomerAgreementOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ConfirmCustomerAgreementError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmCustomerAgreementOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/ConfirmCustomerAgreementOperationRequest.cs` |
| `XAmzTargetConfirmCustomerAgreement` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetConfirmCustomerAgreement.cs` |
| `ConfirmCustomerAgreementError` | `src/AmazonDirectConnect/Errors/ConfirmCustomerAgreementError.cs` |

### ConfirmPrivateVirtualInterface

- **Auth**: `options.Sigv4`
- **Signature**: `ConfirmPrivateVirtualInterface(ConfirmPrivateVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ConfirmPrivateVirtualInterfaceError>> ConfirmPrivateVirtualInterfaceAsResult(ConfirmPrivateVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ConfirmPrivateVirtualInterfaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmPrivateVirtualInterfaceOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/ConfirmPrivateVirtualInterfaceOperationRequest.cs` |
| `XAmzTargetConfirmPrivateVirtualInterface` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetConfirmPrivateVirtualInterface.cs` |
| `ConfirmPrivateVirtualInterfaceError` | `src/AmazonDirectConnect/Errors/ConfirmPrivateVirtualInterfaceError.cs` |

### ConfirmPublicVirtualInterface

- **Auth**: `options.Sigv4`
- **Signature**: `ConfirmPublicVirtualInterface(ConfirmPublicVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ConfirmPublicVirtualInterfaceError>> ConfirmPublicVirtualInterfaceAsResult(ConfirmPublicVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ConfirmPublicVirtualInterfaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmPublicVirtualInterfaceOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/ConfirmPublicVirtualInterfaceOperationRequest.cs` |
| `XAmzTargetConfirmPublicVirtualInterface` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetConfirmPublicVirtualInterface.cs` |
| `ConfirmPublicVirtualInterfaceError` | `src/AmazonDirectConnect/Errors/ConfirmPublicVirtualInterfaceError.cs` |

### ConfirmTransitVirtualInterface

- **Auth**: `options.Sigv4`
- **Signature**: `ConfirmTransitVirtualInterface(ConfirmTransitVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ConfirmTransitVirtualInterfaceError>> ConfirmTransitVirtualInterfaceAsResult(ConfirmTransitVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ConfirmTransitVirtualInterfaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmTransitVirtualInterfaceOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/ConfirmTransitVirtualInterfaceOperationRequest.cs` |
| `XAmzTargetConfirmTransitVirtualInterface` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetConfirmTransitVirtualInterface.cs` |
| `ConfirmTransitVirtualInterfaceError` | `src/AmazonDirectConnect/Errors/ConfirmTransitVirtualInterfaceError.cs` |

### CreateBgpPeer

- **Auth**: `options.Sigv4`
- **Signature**: `CreateBgpPeer(CreateBgpPeerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateBgpPeerError>> CreateBgpPeerAsResult(CreateBgpPeerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateBgpPeerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBgpPeerOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/CreateBgpPeerOperationRequest.cs` |
| `XAmzTargetCreateBgpPeer` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetCreateBgpPeer.cs` |
| `CreateBgpPeerError` | `src/AmazonDirectConnect/Errors/CreateBgpPeerError.cs` |

### CreateConnection

- **Auth**: `options.Sigv4`
- **Signature**: `CreateConnection(CreateConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateConnectionError>> CreateConnectionAsResult(CreateConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConnectionOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/CreateConnectionOperationRequest.cs` |
| `XAmzTargetCreateConnection` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetCreateConnection.cs` |
| `CreateConnectionError` | `src/AmazonDirectConnect/Errors/CreateConnectionError.cs` |

### CreateDirectConnectGateway

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDirectConnectGateway(CreateDirectConnectGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDirectConnectGatewayError>> CreateDirectConnectGatewayAsResult(CreateDirectConnectGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDirectConnectGatewayError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDirectConnectGatewayOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/CreateDirectConnectGatewayOperationRequest.cs` |
| `XAmzTargetCreateDirectConnectGateway` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetCreateDirectConnectGateway.cs` |
| `CreateDirectConnectGatewayError` | `src/AmazonDirectConnect/Errors/CreateDirectConnectGatewayError.cs` |

### CreateDirectConnectGatewayAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDirectConnectGatewayAssociation(CreateDirectConnectGatewayAssociationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDirectConnectGatewayAssociationError>> CreateDirectConnectGatewayAssociationAsResult(CreateDirectConnectGatewayAssociationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDirectConnectGatewayAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDirectConnectGatewayAssociationOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/CreateDirectConnectGatewayAssociationOperationRequest.cs` |
| `XAmzTargetCreateDirectConnectGatewayAssociation` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetCreateDirectConnectGatewayAssociation.cs` |
| `CreateDirectConnectGatewayAssociationError` | `src/AmazonDirectConnect/Errors/CreateDirectConnectGatewayAssociationError.cs` |

### CreateDirectConnectGatewayAssociationProposal

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDirectConnectGatewayAssociationProposal(CreateDirectConnectGatewayAssociationProposalOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDirectConnectGatewayAssociationProposalError>> CreateDirectConnectGatewayAssociationProposalAsResult(CreateDirectConnectGatewayAssociationProposalOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDirectConnectGatewayAssociationProposalError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDirectConnectGatewayAssociationProposalOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/CreateDirectConnectGatewayAssociationProposalOperationRequest.cs` |
| `XAmzTargetCreateDirectConnectGatewayAssociationProposal` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetCreateDirectConnectGatewayAssociationProposal.cs` |
| `CreateDirectConnectGatewayAssociationProposalError` | `src/AmazonDirectConnect/Errors/CreateDirectConnectGatewayAssociationProposalError.cs` |

### CreateInterconnect

- **Auth**: `options.Sigv4`
- **Signature**: `CreateInterconnect(CreateInterconnectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateInterconnectError>> CreateInterconnectAsResult(CreateInterconnectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateInterconnectError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateInterconnectOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/CreateInterconnectOperationRequest.cs` |
| `XAmzTargetCreateInterconnect` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetCreateInterconnect.cs` |
| `CreateInterconnectError` | `src/AmazonDirectConnect/Errors/CreateInterconnectError.cs` |

### CreateLag

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLag(CreateLagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateLagError>> CreateLagAsResult(CreateLagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLagError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLagOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/CreateLagOperationRequest.cs` |
| `XAmzTargetCreateLag` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetCreateLag.cs` |
| `CreateLagError` | `src/AmazonDirectConnect/Errors/CreateLagError.cs` |

### CreatePrivateVirtualInterface

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePrivateVirtualInterface(CreatePrivateVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreatePrivateVirtualInterfaceError>> CreatePrivateVirtualInterfaceAsResult(CreatePrivateVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePrivateVirtualInterfaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePrivateVirtualInterfaceOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/CreatePrivateVirtualInterfaceOperationRequest.cs` |
| `XAmzTargetCreatePrivateVirtualInterface` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetCreatePrivateVirtualInterface.cs` |
| `CreatePrivateVirtualInterfaceError` | `src/AmazonDirectConnect/Errors/CreatePrivateVirtualInterfaceError.cs` |

### CreatePublicVirtualInterface

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePublicVirtualInterface(CreatePublicVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreatePublicVirtualInterfaceError>> CreatePublicVirtualInterfaceAsResult(CreatePublicVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePublicVirtualInterfaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePublicVirtualInterfaceOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/CreatePublicVirtualInterfaceOperationRequest.cs` |
| `XAmzTargetCreatePublicVirtualInterface` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetCreatePublicVirtualInterface.cs` |
| `CreatePublicVirtualInterfaceError` | `src/AmazonDirectConnect/Errors/CreatePublicVirtualInterfaceError.cs` |

### CreateTransitVirtualInterface

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTransitVirtualInterface(CreateTransitVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateTransitVirtualInterfaceError>> CreateTransitVirtualInterfaceAsResult(CreateTransitVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateTransitVirtualInterfaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTransitVirtualInterfaceOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/CreateTransitVirtualInterfaceOperationRequest.cs` |
| `XAmzTargetCreateTransitVirtualInterface` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetCreateTransitVirtualInterface.cs` |
| `CreateTransitVirtualInterfaceError` | `src/AmazonDirectConnect/Errors/CreateTransitVirtualInterfaceError.cs` |

### DeleteBgpPeer

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteBgpPeer(DeleteBgpPeerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteBgpPeerError>> DeleteBgpPeerAsResult(DeleteBgpPeerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteBgpPeerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteBgpPeerOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DeleteBgpPeerOperationRequest.cs` |
| `XAmzTargetDeleteBgpPeer` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDeleteBgpPeer.cs` |
| `DeleteBgpPeerError` | `src/AmazonDirectConnect/Errors/DeleteBgpPeerError.cs` |

### DeleteConnection

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConnection(DeleteConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteConnectionError>> DeleteConnectionAsResult(DeleteConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConnectionOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DeleteConnectionOperationRequest.cs` |
| `XAmzTargetDeleteConnection` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDeleteConnection.cs` |
| `DeleteConnectionError` | `src/AmazonDirectConnect/Errors/DeleteConnectionError.cs` |

### DeleteDirectConnectGateway

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDirectConnectGateway(DeleteDirectConnectGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDirectConnectGatewayError>> DeleteDirectConnectGatewayAsResult(DeleteDirectConnectGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDirectConnectGatewayError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDirectConnectGatewayOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DeleteDirectConnectGatewayOperationRequest.cs` |
| `XAmzTargetDeleteDirectConnectGateway` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDeleteDirectConnectGateway.cs` |
| `DeleteDirectConnectGatewayError` | `src/AmazonDirectConnect/Errors/DeleteDirectConnectGatewayError.cs` |

### DeleteDirectConnectGatewayAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDirectConnectGatewayAssociation(DeleteDirectConnectGatewayAssociationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDirectConnectGatewayAssociationError>> DeleteDirectConnectGatewayAssociationAsResult(DeleteDirectConnectGatewayAssociationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDirectConnectGatewayAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDirectConnectGatewayAssociationOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DeleteDirectConnectGatewayAssociationOperationRequest.cs` |
| `XAmzTargetDeleteDirectConnectGatewayAssociation` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDeleteDirectConnectGatewayAssociation.cs` |
| `DeleteDirectConnectGatewayAssociationError` | `src/AmazonDirectConnect/Errors/DeleteDirectConnectGatewayAssociationError.cs` |

### DeleteDirectConnectGatewayAssociationProposal

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDirectConnectGatewayAssociationProposal(DeleteDirectConnectGatewayAssociationProposalOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDirectConnectGatewayAssociationProposalError>> DeleteDirectConnectGatewayAssociationProposalAsResult(DeleteDirectConnectGatewayAssociationProposalOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDirectConnectGatewayAssociationProposalError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDirectConnectGatewayAssociationProposalOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DeleteDirectConnectGatewayAssociationProposalOperationRequest.cs` |
| `XAmzTargetDeleteDirectConnectGatewayAssociationProposal` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDeleteDirectConnectGatewayAssociationProposal.cs` |
| `DeleteDirectConnectGatewayAssociationProposalError` | `src/AmazonDirectConnect/Errors/DeleteDirectConnectGatewayAssociationProposalError.cs` |

### DeleteInterconnect

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteInterconnect(DeleteInterconnectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteInterconnectError>> DeleteInterconnectAsResult(DeleteInterconnectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteInterconnectError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteInterconnectOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DeleteInterconnectOperationRequest.cs` |
| `XAmzTargetDeleteInterconnect` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDeleteInterconnect.cs` |
| `DeleteInterconnectError` | `src/AmazonDirectConnect/Errors/DeleteInterconnectError.cs` |

### DeleteLag

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLag(DeleteLagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteLagError>> DeleteLagAsResult(DeleteLagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLagError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLagOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DeleteLagOperationRequest.cs` |
| `XAmzTargetDeleteLag` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDeleteLag.cs` |
| `DeleteLagError` | `src/AmazonDirectConnect/Errors/DeleteLagError.cs` |

### DeleteVirtualInterface

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVirtualInterface(DeleteVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteVirtualInterfaceError>> DeleteVirtualInterfaceAsResult(DeleteVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteVirtualInterfaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteVirtualInterfaceOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DeleteVirtualInterfaceOperationRequest.cs` |
| `XAmzTargetDeleteVirtualInterface` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDeleteVirtualInterface.cs` |
| `DeleteVirtualInterfaceError` | `src/AmazonDirectConnect/Errors/DeleteVirtualInterfaceError.cs` |

### DescribeConnectionLoa

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeConnectionLoa(DescribeConnectionLoaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeConnectionLoaError>> DescribeConnectionLoaAsResult(DescribeConnectionLoaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeConnectionLoaError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeConnectionLoaOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeConnectionLoaOperationRequest.cs` |
| `XAmzTargetDescribeConnectionLoa` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDescribeConnectionLoa.cs` |
| `DescribeConnectionLoaError` | `src/AmazonDirectConnect/Errors/DescribeConnectionLoaError.cs` |

### DescribeConnections

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeConnections(DescribeConnectionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeConnectionsError>> DescribeConnectionsAsResult(DescribeConnectionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeConnectionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeConnectionsOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeConnectionsOperationRequest.cs` |
| `XAmzTargetDescribeConnections` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDescribeConnections.cs` |
| `DescribeConnectionsError` | `src/AmazonDirectConnect/Errors/DescribeConnectionsError.cs` |

### DescribeConnectionsOnInterconnect

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeConnectionsOnInterconnect(DescribeConnectionsOnInterconnectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeConnectionsOnInterconnectError>> DescribeConnectionsOnInterconnectAsResult(DescribeConnectionsOnInterconnectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeConnectionsOnInterconnectError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeConnectionsOnInterconnectOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeConnectionsOnInterconnectOperationRequest.cs` |
| `XAmzTargetDescribeConnectionsOnInterconnect` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDescribeConnectionsOnInterconnect.cs` |
| `DescribeConnectionsOnInterconnectError` | `src/AmazonDirectConnect/Errors/DescribeConnectionsOnInterconnectError.cs` |

### DescribeCustomerMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCustomerMetadata(DescribeCustomerMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeCustomerMetadataError>> DescribeCustomerMetadataAsResult(DescribeCustomerMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeCustomerMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCustomerMetadataRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeCustomerMetadataRequest.cs` |
| `XAmzTargetDescribeCustomerMetadata` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDescribeCustomerMetadata.cs` |
| `DescribeCustomerMetadataError` | `src/AmazonDirectConnect/Errors/DescribeCustomerMetadataError.cs` |

### DescribeDirectConnectGatewayAssociationProposals

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDirectConnectGatewayAssociationProposals(DescribeDirectConnectGatewayAssociationProposalsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDirectConnectGatewayAssociationProposalsError>> DescribeDirectConnectGatewayAssociationProposalsAsResult(DescribeDirectConnectGatewayAssociationProposalsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDirectConnectGatewayAssociationProposalsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDirectConnectGatewayAssociationProposalsOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeDirectConnectGatewayAssociationProposalsOperationRequest.cs` |
| `XAmzTargetDescribeDirectConnectGatewayAssociationProposals` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDescribeDirectConnectGatewayAssociationProposals.cs` |
| `DescribeDirectConnectGatewayAssociationProposalsError` | `src/AmazonDirectConnect/Errors/DescribeDirectConnectGatewayAssociationProposalsError.cs` |

### DescribeDirectConnectGatewayAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDirectConnectGatewayAssociations(DescribeDirectConnectGatewayAssociationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDirectConnectGatewayAssociationsError>> DescribeDirectConnectGatewayAssociationsAsResult(DescribeDirectConnectGatewayAssociationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDirectConnectGatewayAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDirectConnectGatewayAssociationsOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeDirectConnectGatewayAssociationsOperationRequest.cs` |
| `XAmzTargetDescribeDirectConnectGatewayAssociations` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDescribeDirectConnectGatewayAssociations.cs` |
| `DescribeDirectConnectGatewayAssociationsError` | `src/AmazonDirectConnect/Errors/DescribeDirectConnectGatewayAssociationsError.cs` |

### DescribeDirectConnectGatewayAttachments

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDirectConnectGatewayAttachments(DescribeDirectConnectGatewayAttachmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDirectConnectGatewayAttachmentsError>> DescribeDirectConnectGatewayAttachmentsAsResult(DescribeDirectConnectGatewayAttachmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDirectConnectGatewayAttachmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDirectConnectGatewayAttachmentsOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeDirectConnectGatewayAttachmentsOperationRequest.cs` |
| `XAmzTargetDescribeDirectConnectGatewayAttachments` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDescribeDirectConnectGatewayAttachments.cs` |
| `DescribeDirectConnectGatewayAttachmentsError` | `src/AmazonDirectConnect/Errors/DescribeDirectConnectGatewayAttachmentsError.cs` |

### DescribeDirectConnectGateways

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDirectConnectGateways(DescribeDirectConnectGatewaysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDirectConnectGatewaysError>> DescribeDirectConnectGatewaysAsResult(DescribeDirectConnectGatewaysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDirectConnectGatewaysError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDirectConnectGatewaysOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeDirectConnectGatewaysOperationRequest.cs` |
| `XAmzTargetDescribeDirectConnectGateways` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDescribeDirectConnectGateways.cs` |
| `DescribeDirectConnectGatewaysError` | `src/AmazonDirectConnect/Errors/DescribeDirectConnectGatewaysError.cs` |

### DescribeHostedConnections

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeHostedConnections(DescribeHostedConnectionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeHostedConnectionsError>> DescribeHostedConnectionsAsResult(DescribeHostedConnectionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeHostedConnectionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeHostedConnectionsOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeHostedConnectionsOperationRequest.cs` |
| `XAmzTargetDescribeHostedConnections` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDescribeHostedConnections.cs` |
| `DescribeHostedConnectionsError` | `src/AmazonDirectConnect/Errors/DescribeHostedConnectionsError.cs` |

### DescribeInterconnectLoa

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInterconnectLoa(DescribeInterconnectLoaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeInterconnectLoaError>> DescribeInterconnectLoaAsResult(DescribeInterconnectLoaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeInterconnectLoaError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeInterconnectLoaOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeInterconnectLoaOperationRequest.cs` |
| `XAmzTargetDescribeInterconnectLoa` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDescribeInterconnectLoa.cs` |
| `DescribeInterconnectLoaError` | `src/AmazonDirectConnect/Errors/DescribeInterconnectLoaError.cs` |

### DescribeInterconnects

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInterconnects(DescribeInterconnectsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeInterconnectsError>> DescribeInterconnectsAsResult(DescribeInterconnectsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeInterconnectsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeInterconnectsOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeInterconnectsOperationRequest.cs` |
| `XAmzTargetDescribeInterconnects` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDescribeInterconnects.cs` |
| `DescribeInterconnectsError` | `src/AmazonDirectConnect/Errors/DescribeInterconnectsError.cs` |

### DescribeLags

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLags(DescribeLagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeLagsError>> DescribeLagsAsResult(DescribeLagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeLagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLagsOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeLagsOperationRequest.cs` |
| `XAmzTargetDescribeLags` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDescribeLags.cs` |
| `DescribeLagsError` | `src/AmazonDirectConnect/Errors/DescribeLagsError.cs` |

### DescribeLoa

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLoa(DescribeLoaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeLoaError>> DescribeLoaAsResult(DescribeLoaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeLoaError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLoaOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeLoaOperationRequest.cs` |
| `XAmzTargetDescribeLoa` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDescribeLoa.cs` |
| `DescribeLoaError` | `src/AmazonDirectConnect/Errors/DescribeLoaError.cs` |

### DescribeLocations

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLocations(DescribeLocationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeLocationsError>> DescribeLocationsAsResult(DescribeLocationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeLocationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLocationsRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeLocationsRequest.cs` |
| `XAmzTargetDescribeLocations` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDescribeLocations.cs` |
| `DescribeLocationsError` | `src/AmazonDirectConnect/Errors/DescribeLocationsError.cs` |

### DescribeRouterConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRouterConfiguration(DescribeRouterConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeRouterConfigurationError>> DescribeRouterConfigurationAsResult(DescribeRouterConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeRouterConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeRouterConfigurationOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeRouterConfigurationOperationRequest.cs` |
| `XAmzTargetDescribeRouterConfiguration` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDescribeRouterConfiguration.cs` |
| `DescribeRouterConfigurationError` | `src/AmazonDirectConnect/Errors/DescribeRouterConfigurationError.cs` |

### DescribeTags

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTags(DescribeTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeTagsError>> DescribeTagsAsResult(DescribeTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTagsOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeTagsOperationRequest.cs` |
| `XAmzTargetDescribeTags` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDescribeTags.cs` |
| `DescribeTagsError` | `src/AmazonDirectConnect/Errors/DescribeTagsError.cs` |

### DescribeVirtualGateways

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVirtualGateways(DescribeVirtualGatewaysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeVirtualGatewaysError>> DescribeVirtualGatewaysAsResult(DescribeVirtualGatewaysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeVirtualGatewaysError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeVirtualGatewaysRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeVirtualGatewaysRequest.cs` |
| `XAmzTargetDescribeVirtualGateways` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDescribeVirtualGateways.cs` |
| `DescribeVirtualGatewaysError` | `src/AmazonDirectConnect/Errors/DescribeVirtualGatewaysError.cs` |

### DescribeVirtualInterfaces

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVirtualInterfaces(DescribeVirtualInterfacesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeVirtualInterfacesError>> DescribeVirtualInterfacesAsResult(DescribeVirtualInterfacesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeVirtualInterfacesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeVirtualInterfacesOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DescribeVirtualInterfacesOperationRequest.cs` |
| `XAmzTargetDescribeVirtualInterfaces` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDescribeVirtualInterfaces.cs` |
| `DescribeVirtualInterfacesError` | `src/AmazonDirectConnect/Errors/DescribeVirtualInterfacesError.cs` |

### DisassociateConnectionFromLag

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateConnectionFromLag(DisassociateConnectionFromLagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisassociateConnectionFromLagError>> DisassociateConnectionFromLagAsResult(DisassociateConnectionFromLagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateConnectionFromLagError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateConnectionFromLagOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DisassociateConnectionFromLagOperationRequest.cs` |
| `XAmzTargetDisassociateConnectionFromLag` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDisassociateConnectionFromLag.cs` |
| `DisassociateConnectionFromLagError` | `src/AmazonDirectConnect/Errors/DisassociateConnectionFromLagError.cs` |

### DisassociateMacSecKey

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateMacSecKey(DisassociateMacSecKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisassociateMacSecKeyError>> DisassociateMacSecKeyAsResult(DisassociateMacSecKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateMacSecKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateMacSecKeyOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/DisassociateMacSecKeyOperationRequest.cs` |
| `XAmzTargetDisassociateMacSecKey` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDisassociateMacSecKey.cs` |
| `DisassociateMacSecKeyError` | `src/AmazonDirectConnect/Errors/DisassociateMacSecKeyError.cs` |

### ListVirtualInterfaceTestHistory

- **Auth**: `options.Sigv4`
- **Signature**: `ListVirtualInterfaceTestHistory(ListVirtualInterfaceTestHistoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListVirtualInterfaceTestHistoryError>> ListVirtualInterfaceTestHistoryAsResult(ListVirtualInterfaceTestHistoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListVirtualInterfaceTestHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListVirtualInterfaceTestHistoryOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/ListVirtualInterfaceTestHistoryOperationRequest.cs` |
| `XAmzTargetListVirtualInterfaceTestHistory` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetListVirtualInterfaceTestHistory.cs` |
| `ListVirtualInterfaceTestHistoryError` | `src/AmazonDirectConnect/Errors/ListVirtualInterfaceTestHistoryError.cs` |

### StartBgpFailoverTest

- **Auth**: `options.Sigv4`
- **Signature**: `StartBgpFailoverTest(StartBgpFailoverTestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartBgpFailoverTestError>> StartBgpFailoverTestAsResult(StartBgpFailoverTestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartBgpFailoverTestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartBgpFailoverTestOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/StartBgpFailoverTestOperationRequest.cs` |
| `XAmzTargetStartBgpFailoverTest` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetStartBgpFailoverTest.cs` |
| `StartBgpFailoverTestError` | `src/AmazonDirectConnect/Errors/StartBgpFailoverTestError.cs` |

### StopBgpFailoverTest

- **Auth**: `options.Sigv4`
- **Signature**: `StopBgpFailoverTest(StopBgpFailoverTestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StopBgpFailoverTestError>> StopBgpFailoverTestAsResult(StopBgpFailoverTestOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopBgpFailoverTestError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopBgpFailoverTestOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/StopBgpFailoverTestOperationRequest.cs` |
| `XAmzTargetStopBgpFailoverTest` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetStopBgpFailoverTest.cs` |
| `StopBgpFailoverTestError` | `src/AmazonDirectConnect/Errors/StopBgpFailoverTestError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagResourceError>> TagResourceAsResult(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/TagResourceOperationRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonDirectConnect/Errors/TagResourceError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagResourceError>> UntagResourceAsResult(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/UntagResourceOperationRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonDirectConnect/Errors/UntagResourceError.cs` |

### UpdateConnection

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConnection(UpdateConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateConnectionError>> UpdateConnectionAsResult(UpdateConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConnectionOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/UpdateConnectionOperationRequest.cs` |
| `XAmzTargetUpdateConnection` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetUpdateConnection.cs` |
| `UpdateConnectionError` | `src/AmazonDirectConnect/Errors/UpdateConnectionError.cs` |

### UpdateDirectConnectGateway

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDirectConnectGateway(UpdateDirectConnectGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateDirectConnectGatewayError>> UpdateDirectConnectGatewayAsResult(UpdateDirectConnectGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDirectConnectGatewayError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDirectConnectGatewayOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/UpdateDirectConnectGatewayOperationRequest.cs` |
| `XAmzTargetUpdateDirectConnectGateway` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetUpdateDirectConnectGateway.cs` |
| `UpdateDirectConnectGatewayError` | `src/AmazonDirectConnect/Errors/UpdateDirectConnectGatewayError.cs` |

### UpdateDirectConnectGatewayAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDirectConnectGatewayAssociation(UpdateDirectConnectGatewayAssociationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateDirectConnectGatewayAssociationError>> UpdateDirectConnectGatewayAssociationAsResult(UpdateDirectConnectGatewayAssociationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDirectConnectGatewayAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDirectConnectGatewayAssociationOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/UpdateDirectConnectGatewayAssociationOperationRequest.cs` |
| `XAmzTargetUpdateDirectConnectGatewayAssociation` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetUpdateDirectConnectGatewayAssociation.cs` |
| `UpdateDirectConnectGatewayAssociationError` | `src/AmazonDirectConnect/Errors/UpdateDirectConnectGatewayAssociationError.cs` |

### UpdateLag

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLag(UpdateLagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateLagError>> UpdateLagAsResult(UpdateLagOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateLagError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLagOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/UpdateLagOperationRequest.cs` |
| `XAmzTargetUpdateLag` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetUpdateLag.cs` |
| `UpdateLagError` | `src/AmazonDirectConnect/Errors/UpdateLagError.cs` |

### UpdateVirtualInterfaceAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateVirtualInterfaceAttributes(UpdateVirtualInterfaceAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateVirtualInterfaceAttributesError>> UpdateVirtualInterfaceAttributesAsResult(UpdateVirtualInterfaceAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateVirtualInterfaceAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateVirtualInterfaceAttributesOperationRequest` | `src/AmazonDirectConnect/Requests/AwsDirectConnect/UpdateVirtualInterfaceAttributesOperationRequest.cs` |
| `XAmzTargetUpdateVirtualInterfaceAttributes` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetUpdateVirtualInterfaceAttributes.cs` |
| `UpdateVirtualInterfaceAttributesError` | `src/AmazonDirectConnect/Errors/UpdateVirtualInterfaceAttributesError.cs` |

