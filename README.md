# Library.Elasticsearch

An ABP module library for configuring Elasticsearch (NEST 7.x) and providing helpers for indexing, searching, filtering, paging, counting, and dynamic Elasticsearch documents.

## Features

- `LibraryElasticsearch` ABP module binds the `Elasticsearch` configuration section and registers `IElasticsearchConfiguration` and `IElasticsearchManager`
- `IElasticsearchManager`:
  - `CreateClient()` builds an `IElasticClient` with JsonNet serializer, API versioning header, optional basic auth, and default index
  - `Map<TDoc>(indexName, property)` / `MapDocuments()` configure default index mappings
- `ElasticsearchExtensions`:
  - Tenant-aware index creation with analyzers and dynamic templates: `CreateIndexAsync<TDoc>()`
  - Search and retrieval: `QueryAsync<TDoc>()`, `ScrollDocumentAsync<TDoc>()`, `GetByIdAsync<TDocument>()`, `GetByEntityTypeAsync<TDocument>()`, `GetSearchDescriptor<TDoc>()`
  - Aggregation/counting: `CountAsync<TDoc>()`, `CountByFieldAsync<TDoc>()`
  - AutoMapper helper: `DynamicAttributes<TSrc, TDes, TProp>()`
  - Helpers: `ConvertToDataType()`, `GetIndexName()`, `GetFieldName()`, `FieldName()`, `UpperFirst()`
  - `ElasticsearchConfigurationExtensions.Elasticsearch(this IModuleConfigurations)` resolves `IElasticsearchConfiguration`
- Fluent search requests: `SearchRequest` and `PageRequest<TDoc>` with `And`, `Or`, `AndNot`, `OrNot`, `ForTenant`, `Paging`, `Next`, `Asc`, `Desc`, `Descending`, `Script`, `SearchAfter`, `Sizing`, `Scroll`
- Filter model and factories: `TermFilter`, `TermsFilter`, `MatchFilter`, `MultiMatchFilter`, `DateFilter`, `NumberFilter`, `RegexFilter`, `NestedFilter`, `NotNullFilter`, `Payload`, `FilterFactory`
- Dynamic document base classes: `ElasticNestedEntity`, `NestedAttributes`, `IElasticNestedEntity`
- Response wrapper: `SearchResponse<TDoc>` with `Total`, `ScrollId`, and `Documents`

## Requirements

- .NET 9.0 or later

## Dependencies

- `Abp` 9.4.2
- `AutoMapper` 13.0.1
- `Microsoft.Extensions.Configuration` 9.0.9
- `Microsoft.Extensions.Configuration.Binder` 9.0.9
- `NEST` 7.17.5
- `NEST.JsonNetSerializer` 7.17.5

## Configuration

The module binds the `Elasticsearch` section from `IConfiguration` inside `PreInitialize`:

```json
{
  "Elasticsearch": {
    "ConnectionStrings": "http://localhost:9200",
    "Username": "elastic",
    "Password": "",
    "DefaultIndex": "defaultIndex"
  }
}
```

| Key | Default | Description |
| --- | --- | --- |
| `Elasticsearch:ConnectionStrings` | `http://localhost:9200` | One URI or a comma-separated list of Elasticsearch node URIs. Multiple nodes use a sniffing connection pool. |
| `Elasticsearch:Username` | `elastic` | Basic auth username. Basic auth is only enabled when this value is non-empty. |
| `Elasticsearch:Password` | `""` | Basic auth password. |
| `Elasticsearch:DefaultIndex` | `defaultIndex` | Default index name applied to the client when non-empty. |

## Usage

1. Depend on `LibraryElasticsearch` in your ABP module:

```csharp
using Abp.Modules;
using Library.Elasticsearch;

[DependsOn(typeof(LibraryElasticsearch))]
public class MyAppModule : AbpModule
{
}
```

2. Define a document type with an `ElasticsearchType` attribute and inherit `ElasticNestedEntity`:

```csharp
using Library.Elasticsearch.Documents;
using Nest;

[ElasticsearchType(RelationName = "my_document", IdProperty = nameof(Id))]
public class MyDocument : ElasticNestedEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}
```

3. Create the client and create a tenant-aware index:

```csharp
using Library.Elasticsearch.Configurations;

public class MyIndexService
{
    private readonly IElasticsearchManager _manager;

    public MyIndexService(IElasticsearchManager manager)
    {
        _manager = manager;
    }

    public async Task InitializeAsync(int? tenantId)
    {
        var client = _manager.CreateClient();

        _manager
            .Map<MyDocument>("my_document", d => d.Id)
            .MapDocuments();

        await client.CreateIndexAsync<MyDocument>(tenantId);
    }
}
```

Index naming: `{tenantId}_{RelationName}` when `tenantId` has a value, otherwise `RelationName`. Calling `CreateIndexAsync` when the index already exists returns `true`.

4. Query with a paged, filtered request:

```csharp
using Library.Elasticsearch.Filters;
using Library.Elasticsearch.Requests;

var request = PageRequest<MyDocument>.Empty()
    .ForTenant(1)
    .And(new TermFilter("name.keyword", "Alice"))
    .Paging(currentPage: 1, pageSize: 20)
    .Asc(d => d.Name);

var response = await client.QueryAsync<MyDocument>(request);
```

## Notes

- `LibraryElasticsearch` registers `IElasticsearchConfiguration` as a singleton instance via Castle Windsor (`IocManager.IocContainer`), `IElasticsearchManager` via `IocManager.Register`, and registers the assembly by convention in `Initialize()`.
- `CreateIndexAsync<TDoc>` requires `[ElasticsearchType]` with both `RelationName` and `IdProperty`; it throws `ArgumentNullException` if they are missing or if the id property cannot be found.
- `QueryAsync<TDoc>` searches raw `IDictionary<string, object>` documents, converts them to `TDoc` instances via `Activator.CreateInstance`, and fetches the total count with `CountAsync`.
- Invalid Elasticsearch responses throw `ElasticsearchClientException` with `DebugInformation`.
- `MapDocuments()` scans loaded assemblies in the current `AppDomain` for types marked with `[ElasticsearchType]` and maps types that have a `RelationName`; optional `IdProperty` is applied when present.
- `CreateIndexAsync` creates custom analyzers `accents` (standard tokenizer + lowercase/asciifolding) and `digits`, plus dynamic templates for string fields and `*_num` numeric full-text fields.
- `FilterFactory.Filter(IPayload)` converts payload operators (`Eq`, `Ne`, `In`, `Nin`, `Match`, `MultiMatch`, `Lt`, `Lte`, `Gt`, `Gte`, `Between`, `Contain`, `Null`, `NotNull`) into filter expressions and NEST queries.
- `ElasticsearchManager` uses `JsonNetSerializer.Default`.

## Build

```bash
dotnet build Library.Elasticsearch/Library.Elasticsearch.csproj
```
