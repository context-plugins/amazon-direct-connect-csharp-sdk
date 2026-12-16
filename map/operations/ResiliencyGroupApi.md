<!-- Generated file — do not edit; regenerated with the SDK. -->

# ResiliencyGroupApi — operations

Accessor: `client.ResiliencyGroupApi` · Source: `src/AmazonDirectConnect/Api/ResiliencyGroupApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateResiliencyGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateResiliencyGroup(CreateResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateResiliencyGroupError>> CreateResiliencyGroupAsResult(CreateResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateResiliencyGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateResiliencyGroupOperationRequest` | `src/AmazonDirectConnect/Requests/ResiliencyGroupApi/CreateResiliencyGroupOperationRequest.cs` |
| `XAmzTargetAwsDirectConnectResiliencyGroupApi` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetAwsDirectConnectResiliencyGroupApi.cs` |
| `CreateResiliencyGroupError` | `src/AmazonDirectConnect/Errors/CreateResiliencyGroupError.cs` |

### DeleteResiliencyGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteResiliencyGroup(DeleteResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteResiliencyGroupError>> DeleteResiliencyGroupAsResult(DeleteResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteResiliencyGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteResiliencyGroupOperationRequest` | `src/AmazonDirectConnect/Requests/ResiliencyGroupApi/DeleteResiliencyGroupOperationRequest.cs` |
| `XAmzTargetDeleteResiliencyGroup` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetDeleteResiliencyGroup.cs` |
| `DeleteResiliencyGroupError` | `src/AmazonDirectConnect/Errors/DeleteResiliencyGroupError.cs` |

### GetResiliencyGroup

- **Auth**: `options.Sigv4`
- **Signature**: `GetResiliencyGroup(GetResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetResiliencyGroupError>> GetResiliencyGroupAsResult(GetResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetResiliencyGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResiliencyGroupOperationRequest` | `src/AmazonDirectConnect/Requests/ResiliencyGroupApi/GetResiliencyGroupOperationRequest.cs` |
| `XAmzTargetGetResiliencyGroup` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetGetResiliencyGroup.cs` |
| `GetResiliencyGroupError` | `src/AmazonDirectConnect/Errors/GetResiliencyGroupError.cs` |

### ListResiliencyGroups

- **Auth**: `options.Sigv4`
- **Signature**: `ListResiliencyGroups(ListResiliencyGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListResiliencyGroupsError>> ListResiliencyGroupsAsResult(ListResiliencyGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListResiliencyGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListResiliencyGroupsOperationRequest` | `src/AmazonDirectConnect/Requests/ResiliencyGroupApi/ListResiliencyGroupsOperationRequest.cs` |
| `XAmzTargetListResiliencyGroups` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetListResiliencyGroups.cs` |
| `ListResiliencyGroupsError` | `src/AmazonDirectConnect/Errors/ListResiliencyGroupsError.cs` |

### UpdateResiliencyGroup

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateResiliencyGroup(UpdateResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateResiliencyGroupError>> UpdateResiliencyGroupAsResult(UpdateResiliencyGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateResiliencyGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateResiliencyGroupOperationRequest` | `src/AmazonDirectConnect/Requests/ResiliencyGroupApi/UpdateResiliencyGroupOperationRequest.cs` |
| `XAmzTargetUpdateResiliencyGroup` | `src/AmazonDirectConnect/Models/Enums/XAmzTargetUpdateResiliencyGroup.cs` |
| `UpdateResiliencyGroupError` | `src/AmazonDirectConnect/Errors/UpdateResiliencyGroupError.cs` |

