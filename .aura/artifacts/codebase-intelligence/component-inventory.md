# Component Inventory

_Generated 2026-12-04T11:36:34Z at commit `90f9636b10f9e80b2bfaf7c45daa61d01d012f5a` by codebase-intelligence/scan (CRG-only mode; aura-sense opted out)._

Source: `code-review-graph` graph (`.code-review-graph/graph.db`). CRG reports interfaces, enums and records as `Class`.
Vendored/built front-end assets (`core/Piranha.Manager/assets/dist/**`, `core/Piranha.Manager.TinyMCE/assets/tinymce/**`, `*.min.js`, `*.min.css`) are excluded via `.code-review-graphignore`.
Size fields: `lines` = declaration line span; `methods` = CRG Function nodes whose parent is the class in the same file.

## Summary by module

| Module | Files | Classes | Functions |
|---|---|---|---|
| `(root)` | 2 | 0 | 0 |
| `core/Piranha` | 220 | 232 | 533 |
| `core/Piranha.AspNetCore` | 28 | 28 | 62 |
| `core/Piranha.AspNetCore.Hosting` | 5 | 5 | 8 |
| `core/Piranha.AttributeBuilder` | 9 | 10 | 20 |
| `core/Piranha.Azure.BlobStorage` | 5 | 5 | 12 |
| `core/Piranha.ImageSharp` | 2 | 2 | 7 |
| `core/Piranha.Local.FileStorage` | 6 | 6 | 13 |
| `core/Piranha.Manager` | 173 | 128 | 203 |
| `core/Piranha.Manager.LocalAuth` | 4 | 5 | 7 |
| `core/Piranha.Manager.Localization` | 14 | 14 | 1 |
| `core/Piranha.Manager.TinyMCE` | 4 | 3 | 6 |
| `core/Piranha.WebApi` | 8 | 8 | 22 |
| `data/Piranha.Data.EF` | 75 | 76 | 170 |
| `data/Piranha.Data.EF.MySql` | 51 | 51 | 75 |
| `data/Piranha.Data.EF.PostgreSql` | 51 | 51 | 75 |
| `data/Piranha.Data.EF.SQLServer` | 51 | 51 | 75 |
| `data/Piranha.Data.EF.SQLite` | 51 | 51 | 75 |
| `examples/MvcWeb` | 8 | 6 | 6 |
| `examples/RazorWeb` | 7 | 5 | 4 |
| `identity/Piranha.AspNetCore.Identity` | 20 | 20 | 35 |
| `identity/Piranha.AspNetCore.Identity.MySQL` | 5 | 5 | 6 |
| `identity/Piranha.AspNetCore.Identity.PostgreSQL` | 5 | 5 | 6 |
| `identity/Piranha.AspNetCore.Identity.SQLServer` | 5 | 5 | 6 |
| `identity/Piranha.AspNetCore.Identity.SQLite` | 5 | 5 | 6 |
| `test/Piranha.AspNetCore.Identity.Tests` | 1 | 1 | 1 |
| `test/Piranha.Manager.Tests` | 1 | 1 | 2 |
| `test/Piranha.Tests` | 39 | 124 | 310 |

## `(root)`

## `core/Piranha`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `Api` | `core/Piranha/Api.cs` | 20-156 | 137 | 2 |
| `App` | `core/Piranha/App.cs` | 23-372 | 350 | 5 |
| `CacheLevel` | `core/Piranha/Cache/CacheLevel.cs` | 16-34 | 19 | 0 |
| `ICache` | `core/Piranha/Cache/ICache.cs` | 16-42 | 27 | 2 |
| `DistributedCache` | `core/Piranha/Cache/Internal/DistributedCache.cs` | 17-58 | 42 | 3 |
| `MemoryCache` | `core/Piranha/Cache/Internal/MemoryCache.cs` | 16-52 | 37 | 3 |
| `Config` | `core/Piranha/Config.cs` | 19-274 | 256 | 4 |
| `Block` | `core/Piranha/Extend/Block.cs` | 16-50 | 35 | 1 |
| `BlockGroup` | `core/Piranha/Extend/BlockGroup.cs` | 16-22 | 7 | 0 |
| `BlockGroupTypeAttribute` | `core/Piranha/Extend/BlockGroupTypeAttribute.cs` | 18-34 | 17 | 1 |
| `BlockItemTypeAttribute` | `core/Piranha/Extend/BlockItemTypeAttribute.cs` | 16-37 | 22 | 1 |
| `BlockTypeAttribute` | `core/Piranha/Extend/BlockTypeAttribute.cs` | 18-94 | 77 | 0 |
| `AudioBlock` | `core/Piranha/Extend/Blocks/AudioBlock.cs` | 18-36 | 19 | 1 |
| `ColumnBlock` | `core/Piranha/Extend/Blocks/ColumnBlock.cs` | 19-43 | 25 | 1 |
| `ContentBlock` | `core/Piranha/Extend/Blocks/ContentBlock.cs` | 18-35 | 18 | 1 |
| `HtmlBlock` | `core/Piranha/Extend/Blocks/HtmlBlock.cs` | 19-57 | 39 | 2 |
| `ImageAspect` | `core/Piranha/Extend/Blocks/ImageAspect.cs` | 16-38 | 23 | 0 |
| `ImageBlock` | `core/Piranha/Extend/Blocks/ImageBlock.cs` | 18-40 | 23 | 1 |
| `ImageGalleryBlock` | `core/Piranha/Extend/Blocks/ImageGalleryBlock.cs` | 16-18 | 3 | 0 |
| `MarkdownBlock` | `core/Piranha/Extend/Blocks/MarkdownBlock.cs` | 19-59 | 41 | 2 |
| `PageBlock` | `core/Piranha/Extend/Blocks/PageBlock.cs` | 18-35 | 18 | 1 |
| `PostBlock` | `core/Piranha/Extend/Blocks/PostBlock.cs` | 18-35 | 18 | 1 |
| `QuoteBlock` | `core/Piranha/Extend/Blocks/QuoteBlock.cs` | 18-46 | 29 | 2 |
| `SeparatorBlock` | `core/Piranha/Extend/Blocks/SeparatorBlock.cs` | 16-24 | 9 | 1 |
| `TextBlock` | `core/Piranha/Extend/Blocks/TextBlock.cs` | 18-50 | 33 | 2 |
| `VideoBlock` | `core/Piranha/Extend/Blocks/VideoBlock.cs` | 18-36 | 19 | 1 |
| `ContentGroupAttribute` | `core/Piranha/Extend/ContentGroupAttribute.cs` | 16-53 | 38 | 0 |
| `DefaultMarkdown` | `core/Piranha/Extend/DefaultMarkdown.cs` | 16-32 | 17 | 1 |
| `Field` | `core/Piranha/Extend/Field.cs` | 16-20 | 5 | 1 |
| `FieldAttribute` | `core/Piranha/Extend/FieldAttribute.cs` | 18-46 | 29 | 0 |
| `FieldSettingsAttribute` | `core/Piranha/Extend/FieldSettingsAttribute.cs` | 16-17 | 2 | 0 |
| `FieldTypeAttribute` | `core/Piranha/Extend/FieldTypeAttribute.cs` | 16-34 | 19 | 0 |
| `ArchivePageField` | `core/Piranha/Extend/Fields/ArchivePageField.cs` | 16-17 | 2 | 0 |
| `AudioField` | `core/Piranha/Extend/Fields/AudioField.cs` | 18-51 | 34 | 0 |
| `CheckBoxField` | `core/Piranha/Extend/Fields/CheckBoxField.cs` | 16-36 | 21 | 0 |
| `ColorField` | `core/Piranha/Extend/Fields/ColorField.cs` | 16-36 | 21 | 0 |
| `ContentField` | `core/Piranha/Extend/Fields/ContentField.cs` | 16-140 | 125 | 4 |
| `DataSelectField` | `core/Piranha/Extend/Fields/DataSelectField.cs` | 19-113 | 95 | 2 |
| `DataSelectFieldItem` | `core/Piranha/Extend/Fields/DataSelectField.cs` | 118-129 | 12 | 0 |
| `DataSelectFieldBase` | `core/Piranha/Extend/Fields/DataSelectField.cs` | 134-152 | 19 | 1 |
| `DateField` | `core/Piranha/Extend/Fields/DateField.cs` | 16-27 | 12 | 0 |
| `DocumentField` | `core/Piranha/Extend/Fields/DocumentField.cs` | 18-51 | 34 | 0 |
| `HtmlField` | `core/Piranha/Extend/Fields/HtmlField.cs` | 18-60 | 43 | 2 |
| `ImageField` | `core/Piranha/Extend/Fields/ImageField.cs` | 18-67 | 50 | 1 |
| `MarkdownField` | `core/Piranha/Extend/Fields/MarkdownField.cs` | 16-51 | 36 | 2 |
| `MediaField` | `core/Piranha/Extend/Fields/MediaField.cs` | 18-51 | 34 | 0 |
| `MediaFieldBase` | `core/Piranha/Extend/Fields/MediaFieldBase.cs` | 17-123 | 107 | 4 |
| `NumberField` | `core/Piranha/Extend/Fields/NumberField.cs` | 16-36 | 21 | 0 |
| `PageField` | `core/Piranha/Extend/Fields/PageField.cs` | 16-154 | 139 | 5 |
| `PostField` | `core/Piranha/Extend/Fields/PostField.cs` | 16-159 | 144 | 5 |
| `ReadonlyField` | `core/Piranha/Extend/Fields/ReadonlyField.cs` | 16-36 | 21 | 0 |
| `SelectField` | `core/Piranha/Extend/Fields/SelectField.cs` | 18-197 | 180 | 6 |
| `SelectFieldBase` | `core/Piranha/Extend/Fields/SelectFieldBase.cs` | 18-47 | 30 | 2 |
| `SelectFieldItem` | `core/Piranha/Extend/Fields/SelectFieldItem.cs` | 16-27 | 12 | 0 |
| `ColorFieldSettingsAttribute` | `core/Piranha/Extend/Fields/Settings/ColorFieldSettingsAttribute.cs` | 16-28 | 13 | 0 |
| `ContentFieldSettingsAttribute` | `core/Piranha/Extend/Fields/Settings/ContentFieldSettingsAttribute.cs` | 16-23 | 8 | 0 |
| `StringFieldSettingsAttribute` | `core/Piranha/Extend/Fields/Settings/StringFieldSettingsAttribute.cs` | 16-29 | 14 | 0 |
| `TextFieldSettingsAttribute` | `core/Piranha/Extend/Fields/Settings/TextFieldSettingsAttribute.cs` | 16-29 | 14 | 0 |
| `SimpleField` | `core/Piranha/Extend/Fields/SimpleField.cs` | 17-97 | 81 | 3 |
| `StringField` | `core/Piranha/Extend/Fields/StringField.cs` | 16-42 | 27 | 1 |
| `TextField` | `core/Piranha/Extend/Fields/TextField.cs` | 16-42 | 27 | 1 |
| `VideoField` | `core/Piranha/Extend/Fields/VideoField.cs` | 18-51 | 34 | 0 |
| `IField` | `core/Piranha/Extend/IField.cs` | 16-23 | 8 | 1 |
| `IMarkdown` | `core/Piranha/Extend/IMarkdown.cs` | 16-24 | 9 | 1 |
| `IModule` | `core/Piranha/Extend/IModule.cs` | 16-52 | 37 | 1 |
| `ISearchable` | `core/Piranha/Extend/ISearchable.cs` | 16-22 | 7 | 1 |
| `ISerializer` | `core/Piranha/Extend/ISerializer.cs` | 16-31 | 16 | 2 |
| `ITranslatable` | `core/Piranha/Extend/ITranslatable.cs` | 16-16 | 1 | 0 |
| `RegionAttribute` | `core/Piranha/Extend/RegionAttribute.cs` | 18-69 | 52 | 0 |
| `AudioFieldSerializer` | `core/Piranha/Extend/Serializers/AudioFieldSerializer.cs` | 18-38 | 21 | 2 |
| `CheckBoxFieldSerializer` | `core/Piranha/Extend/Serializers/CheckBoxFieldSerializer.cs` | 17-37 | 21 | 2 |
| `ContentFieldSerializer` | `core/Piranha/Extend/Serializers/ContentFieldSerializer.cs` | 18-38 | 21 | 2 |
| `DataSelectFieldSerializer` | `core/Piranha/Extend/Serializers/DataSelectFieldSerializer.cs` | 19-51 | 33 | 2 |
| `DateFieldSerializer` | `core/Piranha/Extend/Serializers/DateFieldSerializer.cs` | 18-54 | 37 | 2 |
| `DocumentFieldSerializer` | `core/Piranha/Extend/Serializers/DocumentFieldSerializer.cs` | 18-38 | 21 | 2 |
| `ImageFieldSerializer` | `core/Piranha/Extend/Serializers/ImageFieldSerializer.cs` | 18-38 | 21 | 2 |
| `IntegerFieldSerializer` | `core/Piranha/Extend/Serializers/IntegerFieldSerializer.cs` | 17-53 | 37 | 2 |
| `MediaFieldSerializer` | `core/Piranha/Extend/Serializers/MediaFieldSerializer.cs` | 18-38 | 21 | 2 |
| `PageFieldSerializer` | `core/Piranha/Extend/Serializers/PageFieldSerializer.cs` | 18-38 | 21 | 2 |
| `PostFieldSerializer` | `core/Piranha/Extend/Serializers/PostFieldSerializer.cs` | 18-38 | 21 | 2 |
| `SelectFieldSerializer` | `core/Piranha/Extend/Serializers/SelectFieldSerializer.cs` | 19-51 | 33 | 2 |
| `StringFieldSerializer` | `core/Piranha/Extend/Serializers/StringFieldSerializer.cs` | 17-37 | 21 | 2 |
| `VideoFieldSerializer` | `core/Piranha/Extend/Serializers/VideoFieldSerializer.cs` | 18-38 | 21 | 2 |
| `PiranhaDistributedCacheExtensions` | `core/Piranha/Extensions/PiranhaDistributedCacheExtensions.cs` | 19-48 | 30 | 2 |
| `PiranhaExtensions` | `core/Piranha/Extensions/PiranhaExtensions.cs` | 14-41 | 28 | 2 |
| `PiranhaMemoryCacheExtensions` | `core/Piranha/Extensions/PiranhaMemoryCacheExtensions.cs` | 19-47 | 29 | 2 |
| `PiranhaStartupExtensions` | `core/Piranha/Extensions/PiranhaStartupExtensions.cs` | 16-32 | 17 | 1 |
| `IApi` | `core/Piranha/IApi.cs` | 18-89 | 72 | 0 |
| `IImageProcessor` | `core/Piranha/IImageProcessor.cs` | 16-72 | 57 | 5 |
| `ISearch` | `core/Piranha/ISearch.cs` | 18-45 | 28 | 1 |
| `IStorage` | `core/Piranha/IStorage.cs` | 18-41 | 24 | 3 |
| `IStorageSession` | `core/Piranha/IStorageSession.cs` | 18-55 | 38 | 3 |
| `Alias` | `core/Piranha/Models/Alias.cs` | 15-57 | 43 | 0 |
| `BlockDisplayMode` | `core/Piranha/Models/BlockDisplayMode.cs` | 13-18 | 6 | 0 |
| `Comment` | `core/Piranha/Models/Comment.cs` | 18-87 | 70 | 0 |
| `Content` | `core/Piranha/Models/Content.cs` | 17-29 | 13 | 1 |
| `ContentBase` | `core/Piranha/Models/ContentBase.cs` | 18-54 | 37 | 0 |
| `ContentGroup` | `core/Piranha/Models/ContentGroup.cs` | 18-52 | 35 | 0 |
| `ContentInfo` | `core/Piranha/Models/ContentInfo.cs` | 17-18 | 2 | 0 |
| `ContentType` | `core/Piranha/Models/ContentType.cs` | 15-85 | 71 | 1 |
| `ContentTypeBase` | `core/Piranha/Models/ContentTypeBase.cs` | 18-58 | 41 | 0 |
| `ContentTypeEditor` | `core/Piranha/Models/ContentTypeEditor.cs` | 16-33 | 18 | 0 |
| `ContentTypeField` | `core/Piranha/Models/ContentTypeField.cs` | 13-52 | 40 | 0 |
| `ContentTypeRegion` | `core/Piranha/Models/ContentTypeRegion.cs` | 13-73 | 61 | 0 |
| `ContentTypeRoute` | `core/Piranha/Models/ContentTypeRoute.cs` | 13-33 | 21 | 0 |
| `DynamicContent` | `core/Piranha/Models/DynamicContent.cs` | 18-40 | 23 | 0 |
| `DynamicPage` | `core/Piranha/Models/DynamicPage.cs` | 18-25 | 8 | 0 |
| `DynamicPost` | `core/Piranha/Models/DynamicPost.cs` | 18-25 | 8 | 0 |
| `DynamicSiteContent` | `core/Piranha/Models/DynamicSiteContent.cs` | 18-25 | 8 | 0 |
| `EditorWidth` | `core/Piranha/Models/EditorWidth.cs` | 13-17 | 5 | 0 |
| `FieldOption` | `core/Piranha/Models/FieldOption.cs` | 17-21 | 5 | 0 |
| `GenericContent` | `core/Piranha/Models/GenericContent.cs` | 18-29 | 12 | 0 |
| `GenericPage` | `core/Piranha/Models/GenericPage.cs` | 17-30 | 14 | 1 |
| `IBlockContent` | `core/Piranha/Models/IBlockContent.cs` | 13-19 | 7 | 0 |
| `ICategorizedContent` | `core/Piranha/Models/ICategorizedContent.cs` | 16-22 | 7 | 0 |
| `ICommentModel` | `core/Piranha/Models/ICommentModel.cs` | 16-23 | 8 | 0 |
| `IContentInfo` | `core/Piranha/Models/IContentInfo.cs` | 17-17 | 1 | 0 |
| `IDynamicContent` | `core/Piranha/Models/IDynamicContent.cs` | 13-19 | 7 | 0 |
| `IMeta` | `core/Piranha/Models/IMeta.cs` | 15-66 | 52 | 0 |
| `ITypeModel` | `core/Piranha/Models/IModel.cs` | 13-19 | 7 | 0 |
| `IRegionList` | `core/Piranha/Models/IRegionList.cs` | 16-43 | 28 | 2 |
| `ITaggedContent` | `core/Piranha/Models/ITaggedContent.cs` | 16-22 | 7 | 0 |
| `Language` | `core/Piranha/Models/Language.cs` | 15-38 | 24 | 0 |
| `Media` | `core/Piranha/Models/Media.cs` | 15-27 | 13 | 0 |
| `MediaBase` | `core/Piranha/Models/MediaBase.cs` | 15-96 | 82 | 0 |
| `MediaContent` | `core/Piranha/Models/MediaContent.cs` | 16-34 | 19 | 0 |
| `BinaryMediaContent` | `core/Piranha/Models/MediaContent.cs` | 39-45 | 7 | 0 |
| `StreamMediaContent` | `core/Piranha/Models/MediaContent.cs` | 50-56 | 7 | 0 |
| `MediaFolder` | `core/Piranha/Models/MediaFolder.cs` | 15-45 | 31 | 0 |
| `MediaFolderSimple` | `core/Piranha/Models/MediaFolder.cs` | 47-61 | 15 | 0 |
| `MediaStructure` | `core/Piranha/Models/MediaStructure.cs` | 13-25 | 13 | 0 |
| `MediaStructureItem` | `core/Piranha/Models/MediaStructureItem.cs` | 13-43 | 31 | 1 |
| `MediaType` | `core/Piranha/Models/MediaType.cs` | 13-21 | 9 | 0 |
| `MediaVersion` | `core/Piranha/Models/MediaVersion.cs` | 13-40 | 28 | 0 |
| `Page` | `core/Piranha/Models/Page.cs` | 16-17 | 2 | 0 |
| `PageBase` | `core/Piranha/Models/PageBase.cs` | 18-56 | 39 | 0 |
| `PageComment` | `core/Piranha/Models/PageComment.cs` | 16-17 | 2 | 0 |
| `PageInfo` | `core/Piranha/Models/PageInfo.cs` | 17-18 | 2 | 0 |
| `PageType` | `core/Piranha/Models/PageType.cs` | 13-77 | 65 | 1 |
| `Param` | `core/Piranha/Models/Param.cs` | 18-53 | 36 | 0 |
| `Post` | `core/Piranha/Models/Post.cs` | 17-30 | 14 | 1 |
| `PostArchive` | `core/Piranha/Models/PostArchive.cs` | 16-58 | 43 | 0 |
| `PostBase` | `core/Piranha/Models/PostBase.cs` | 18-37 | 20 | 0 |
| `PostComment` | `core/Piranha/Models/PostComment.cs` | 16-17 | 2 | 0 |
| `PostInfo` | `core/Piranha/Models/PostInfo.cs` | 17-18 | 2 | 0 |
| `PostType` | `core/Piranha/Models/PostType.cs` | 13-66 | 54 | 1 |
| `RedirectType` | `core/Piranha/Models/RedirectType.cs` | 13-17 | 5 | 0 |
| `RegionDisplayMode` | `core/Piranha/Models/RegionDisplayMode.cs` | 13-18 | 6 | 0 |
| `RegionList` | `core/Piranha/Models/RegionList.cs` | 17-50 | 34 | 1 |
| `RoutedContentBase` | `core/Piranha/Models/RoutedContentBase.cs` | 19-146 | 128 | 0 |
| `Site` | `core/Piranha/Models/Site.cs` | 16-85 | 70 | 0 |
| `SiteContent` | `core/Piranha/Models/SiteContent.cs` | 17-30 | 14 | 1 |
| `SiteContentBase` | `core/Piranha/Models/SiteContentBase.cs` | 16-17 | 2 | 0 |
| `SiteType` | `core/Piranha/Models/SiteType.cs` | 13-42 | 30 | 1 |
| `Sitemap` | `core/Piranha/Models/Sitemap.cs` | 13-14 | 2 | 0 |
| `SitemapItem` | `core/Piranha/Models/SitemapItem.cs` | 13-128 | 116 | 2 |
| `Structure` | `core/Piranha/Models/Structure.cs` | 16-115 | 100 | 3 |
| `StructureItem` | `core/Piranha/Models/StructureItem.cs` | 16-35 | 20 | 0 |
| `Taxonomy` | `core/Piranha/Models/Taxonomy.cs` | 15-51 | 37 | 0 |
| `TaxonomyType` | `core/Piranha/Models/TaxonomyType.cs` | 16-31 | 16 | 0 |
| `TranslationStatus` | `core/Piranha/Models/TranslationStatus.cs` | 16-66 | 51 | 0 |
| `TranslationStatus.TranslationStatusItem` | `core/Piranha/Models/TranslationStatus.cs` | 22-40 | 19 | 0 |
| `TranslationSummary` | `core/Piranha/Models/TranslationSummary.cs` | 16-43 | 28 | 0 |
| `PiranhaServiceBuilder` | `core/Piranha/PiranhaServiceBuilder.cs` | 18-38 | 21 | 1 |
| `IAliasRepository` | `core/Piranha/Repositories/IAliasRepository.cs` | 15-59 | 45 | 5 |
| `IArchiveRepository` | `core/Piranha/Repositories/IArchiveRepository.cs` | 13-40 | 28 | 2 |
| `IContentGroupRepository` | `core/Piranha/Repositories/IContentGroupRepository.cs` | 15-42 | 28 | 3 |
| `IContentRepository` | `core/Piranha/Repositories/IContentRepository.cs` | 15-76 | 62 | 7 |
| `IContentTypeRepository` | `core/Piranha/Repositories/IContentTypeRepository.cs` | 15-49 | 35 | 4 |
| `ILanguageRepository` | `core/Piranha/Repositories/ILanguageRespository.cs` | 15-48 | 34 | 4 |
| `IMediaRepository` | `core/Piranha/Repositories/IMediaRepository.cs` | 15-98 | 84 | 7 |
| `IPageRepository` | `core/Piranha/Repositories/IPageRepository.cs` | 15-166 | 152 | 15 |
| `IPageTypeRepository` | `core/Piranha/Repositories/IPageTypeRepository.cs` | 15-42 | 28 | 3 |
| `IParamRepository` | `core/Piranha/Repositories/IParamRepository.cs` | 15-49 | 35 | 4 |
| `IPostRepository` | `core/Piranha/Repositories/IPostRepository.cs` | 15-190 | 176 | 17 |
| `IPostTypeRepository` | `core/Piranha/Repositories/IPostTypeRepository.cs` | 15-42 | 28 | 3 |
| `ISiteRepository` | `core/Piranha/Repositories/ISiteRepository.cs` | 15-87 | 73 | 7 |
| `ISiteTypeRepository` | `core/Piranha/Repositories/ISiteTypeRepository.cs` | 15-42 | 28 | 3 |
| `AppBlock` | `core/Piranha/Runtime/AppBlock.cs` | 15-69 | 55 | 0 |
| `AppBlockList` | `core/Piranha/Runtime/AppBlockList.cs` | 17-126 | 110 | 3 |
| `AppDataItem` | `core/Piranha/Runtime/AppDataItem.cs` | 16-27 | 12 | 0 |
| `AppDataList` | `core/Piranha/Runtime/AppDataList.cs` | 15-118 | 104 | 5 |
| `AppField` | `core/Piranha/Runtime/AppField.cs` | 13-35 | 23 | 0 |
| `AppFieldList` | `core/Piranha/Runtime/AppFieldList.cs` | 16-71 | 56 | 3 |
| `AppInitMethod` | `core/Piranha/Runtime/AppInitMethod.cs` | 15-50 | 36 | 1 |
| `AppMethod` | `core/Piranha/Runtime/AppMethod.cs` | 16-57 | 42 | 1 |
| `AppModule` | `core/Piranha/Runtime/AppModule.cs` | 15-21 | 7 | 0 |
| `AppModuleList` | `core/Piranha/Runtime/AppModuleList.cs` | 15-42 | 28 | 2 |
| `CachedList` | `core/Piranha/Runtime/CachedList.cs` | 15-51 | 37 | 2 |
| `HookManager` | `core/Piranha/Runtime/HookManager.cs` | 15-433 | 419 | 13 |
| `HookManager.ServiceHooks` | `core/Piranha/Runtime/HookManager.cs` | 20-80 | 61 | 6 |
| `HookManager.ValidationServiceHooks` | `core/Piranha/Runtime/HookManager.cs` | 82-95 | 14 | 1 |
| `HookManager.SitemapServiceHooks` | `core/Piranha/Runtime/HookManager.cs` | 97-119 | 23 | 2 |
| `MediaManager` | `core/Piranha/Runtime/MediaManager.cs` | 15-232 | 218 | 4 |
| `MediaManager.MediaTypeList` | `core/Piranha/Runtime/MediaManager.cs` | 41-79 | 39 | 3 |
| `SerializerManager` | `core/Piranha/Runtime/SerializerManager.cs` | 15-63 | 49 | 3 |
| `PermissionItem` | `core/Piranha/Security/PermissionItem.cs` | 16-38 | 23 | 0 |
| `PermissionManager` | `core/Piranha/Security/PermissionManager.cs` | 16-89 | 74 | 3 |
| `Permission` | `core/Piranha/Security/Permissions.cs` | 16-29 | 14 | 1 |
| `IAliasService` | `core/Piranha/Services/IAliasService.cs` | 15-65 | 51 | 5 |
| `IArchiveService` | `core/Piranha/Services/IArchiveService.cs` | 15-48 | 34 | 1 |
| `IContentFactory` | `core/Piranha/Services/IContentFactory.cs` | 15-85 | 71 | 8 |
| `IContentGroupService` | `core/Piranha/Services/IContentGroupService.cs` | 15-48 | 34 | 3 |
| `IContentService` | `core/Piranha/Services/IContentService.cs` | 15-108 | 94 | 8 |
| `IContentTypeService` | `core/Piranha/Services/IContentTypeService.cs` | 15-61 | 47 | 4 |
| `ILanguageService` | `core/Piranha/Services/ILanguageService.cs` | 15-54 | 40 | 4 |
| `IMediaService` | `core/Piranha/Services/IMediaService.cs` | 15-138 | 124 | 9 |
| `IPageService` | `core/Piranha/Services/IPageService.cs` | 15-234 | 220 | 15 |
| `IPageTypeService` | `core/Piranha/Services/IPageTypeService.cs` | 15-54 | 40 | 3 |
| `IParamService` | `core/Piranha/Services/IParamService.cs` | 15-55 | 41 | 4 |
| `IPostService` | `core/Piranha/Services/IPostService.cs` | 15-275 | 261 | 18 |
| `IPostTypeService` | `core/Piranha/Services/IPostTypeService.cs` | 15-54 | 40 | 3 |
| `ISiteService` | `core/Piranha/Services/ISiteService.cs` | 15-120 | 106 | 9 |
| `ISiteTypeService` | `core/Piranha/Services/ISiteTypeService.cs` | 15-54 | 40 | 3 |
| `AliasService` | `core/Piranha/Services/Internal/AliasService.cs` | 18-274 | 257 | 7 |
| `AliasService.AliasUrlCacheEntry` | `core/Piranha/Services/Internal/AliasService.cs` | 20-24 | 5 | 0 |
| `ArchiveService` | `core/Piranha/Services/Internal/ArchiveService.cs` | 16-123 | 108 | 2 |
| `ContentFactory` | `core/Piranha/Services/Internal/ContentFactory.cs` | 23-606 | 584 | 14 |
| `ContentGroupService` | `core/Piranha/Services/Internal/ContentGroupService.cs` | 18-139 | 122 | 5 |
| `ContentService` | `core/Piranha/Services/Internal/ContentService.cs` | 18-377 | 360 | 9 |
| `ContentTypeService` | `core/Piranha/Services/Internal/ContentTypeService.cs` | 18-192 | 175 | 6 |
| `LanguageService` | `core/Piranha/Services/Internal/LanguageService.cs` | 18-180 | 163 | 6 |
| `MediaService` | `core/Piranha/Services/Internal/MediaService.cs` | 19-692 | 674 | 13 |
| `PageService` | `core/Piranha/Services/Internal/PageService.cs` | 18-1089 | 1072 | 20 |
| `PageTypeService` | `core/Piranha/Services/Internal/PageTypeService.cs` | 18-161 | 144 | 5 |
| `ParamService` | `core/Piranha/Services/Internal/ParamService.cs` | 18-180 | 163 | 5 |
| `PostService` | `core/Piranha/Services/Internal/PostService.cs` | 18-1031 | 1014 | 22 |
| `PostTypeService` | `core/Piranha/Services/Internal/PostTypeService.cs` | 18-161 | 144 | 5 |
| `SiteService` | `core/Piranha/Services/Internal/SiteService.cs` | 18-560 | 543 | 10 |
| `SiteService.SiteMapping` | `core/Piranha/Services/Internal/SiteService.cs` | 20-25 | 6 | 0 |
| `SiteTypeService` | `core/Piranha/Services/Internal/SiteTypeService.cs` | 18-161 | 144 | 5 |
| `Utils` | `core/Piranha/Utils.cs` | 26-1002 | 977 | 15 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `Api.Api` | `core/Piranha/Api.cs` | 107-148 |
| `Api.Dispose` | `core/Piranha/Api.cs` | 153-155 |
| `App.App` | `core/Piranha/App.cs` | 288-302 |
| `App.Init` | `core/Piranha/App.cs` | 307-310 |
| `App.SerializeObject` | `core/Piranha/App.cs` | 318-325 |
| `App.DeserializeObject` | `core/Piranha/App.cs` | 333-340 |
| `App.InitApp` | `core/Piranha/App.cs` | 346-371 |
| `ICache.GetAsync` | `core/Piranha/Cache/ICache.cs` | 25-25 |
| `ICache.Task` | `core/Piranha/Cache/ICache.cs` | 41-41 |
| `DistributedCache.DistributedCache` | `core/Piranha/Cache/Internal/DistributedCache.cs` | 26-33 |
| `DistributedCache.GetAsync` | `core/Piranha/Cache/Internal/DistributedCache.cs` | 36-45 |
| `DistributedCache.Task` | `core/Piranha/Cache/Internal/DistributedCache.cs` | 54-57 |
| `MemoryCache.MemoryCache` | `core/Piranha/Cache/Internal/MemoryCache.cs` | 24-27 |
| `MemoryCache.GetAsync` | `core/Piranha/Cache/Internal/MemoryCache.cs` | 30-37 |
| `MemoryCache.Task` | `core/Piranha/Cache/Internal/MemoryCache.cs` | 47-51 |
| `Config.Config` | `core/Piranha/Config.cs` | 241-244 |
| `Config.T` | `core/Piranha/Config.cs` | 246-252 |
| `Config.SetParam` | `core/Piranha/Config.cs` | 254-266 |
| `Config.Dispose` | `core/Piranha/Config.cs` | 271-273 |
| `Block.GetTitle` | `core/Piranha/Extend/Block.cs` | 32-49 |
| `BlockGroupTypeAttribute.BlockGroupTypeAttribute` | `core/Piranha/Extend/BlockGroupTypeAttribute.cs` | 24-27 |
| `BlockItemTypeAttribute.BlockItemTypeAttribute` | `core/Piranha/Extend/BlockItemTypeAttribute.cs` | 33-36 |
| `AudioBlock.GetTitle` | `core/Piranha/Extend/Blocks/AudioBlock.cs` | 27-35 |
| `ColumnBlock.GetIndexedContent` | `core/Piranha/Extend/Blocks/ColumnBlock.cs` | 25-42 |
| `ContentBlock.GetTitle` | `core/Piranha/Extend/Blocks/ContentBlock.cs` | 27-34 |
| `HtmlBlock.GetTitle` | `core/Piranha/Extend/Blocks/HtmlBlock.cs` | 28-41 |
| `HtmlBlock.GetIndexedContent` | `core/Piranha/Extend/Blocks/HtmlBlock.cs` | 44-47 |
| `ImageBlock.GetTitle` | `core/Piranha/Extend/Blocks/ImageBlock.cs` | 32-39 |
| `MarkdownBlock.GetTitle` | `core/Piranha/Extend/Blocks/MarkdownBlock.cs` | 28-43 |
| `MarkdownBlock.GetIndexedContent` | `core/Piranha/Extend/Blocks/MarkdownBlock.cs` | 46-49 |
| `PageBlock.GetTitle` | `core/Piranha/Extend/Blocks/PageBlock.cs` | 27-34 |
| `PostBlock.GetTitle` | `core/Piranha/Extend/Blocks/PostBlock.cs` | 27-34 |
| `QuoteBlock.GetTitle` | `core/Piranha/Extend/Blocks/QuoteBlock.cs` | 32-39 |
| `QuoteBlock.GetIndexedContent` | `core/Piranha/Extend/Blocks/QuoteBlock.cs` | 42-45 |
| `SeparatorBlock.GetTitle` | `core/Piranha/Extend/Blocks/SeparatorBlock.cs` | 20-23 |
| `TextBlock.GetTitle` | `core/Piranha/Extend/Blocks/TextBlock.cs` | 27-34 |
| `TextBlock.GetIndexedContent` | `core/Piranha/Extend/Blocks/TextBlock.cs` | 37-40 |
| `VideoBlock.GetTitle` | `core/Piranha/Extend/Blocks/VideoBlock.cs` | 27-35 |
| `DefaultMarkdown.Transform` | `core/Piranha/Extend/DefaultMarkdown.cs` | 24-31 |
| `Field.GetTitle` | `core/Piranha/Extend/Field.cs` | 19-19 |
| `ContentField.GetTitle` | `core/Piranha/Extend/Fields/ContentField.cs` | 36-39 |
| `ContentField.Task` | `core/Piranha/Extend/Fields/ContentField.cs` | 45-60 |
| `ContentField.GetHashCode` | `core/Piranha/Extend/Fields/ContentField.cs` | 81-84 |
| `ContentField.Equals` | `core/Piranha/Extend/Fields/ContentField.cs` | 101-108 |
| `DataSelectField.Task` | `core/Piranha/Extend/Fields/DataSelectField.cs` | 73-102 |
| `DataSelectField.GetTitle` | `core/Piranha/Extend/Fields/DataSelectField.cs` | 105-112 |
| `DataSelectFieldBase.GetTitle` | `core/Piranha/Extend/Fields/DataSelectField.cs` | 151-151 |
| `HtmlField.GetTitle` | `core/Piranha/Extend/Fields/HtmlField.cs` | 40-53 |
| `HtmlField.GetIndexedContent` | `core/Piranha/Extend/Fields/HtmlField.cs` | 56-59 |
| `ImageField.Resize` | `core/Piranha/Extend/Fields/ImageField.cs` | 59-66 |
| `MarkdownField.ToHtml` | `core/Piranha/Extend/Fields/MarkdownField.cs` | 41-44 |
| `MarkdownField.GetIndexedContent` | `core/Piranha/Extend/Fields/MarkdownField.cs` | 47-50 |
| `MediaFieldBase.GetTitle` | `core/Piranha/Extend/Fields/MediaFieldBase.cs` | 20-23 |
| `MediaFieldBase.Task` | `core/Piranha/Extend/Fields/MediaFieldBase.cs` | 46-61 |
| `MediaFieldBase.GetHashCode` | `core/Piranha/Extend/Fields/MediaFieldBase.cs` | 64-67 |
| `MediaFieldBase.Equals` | `core/Piranha/Extend/Fields/MediaFieldBase.cs` | 84-91 |
| `PageField.GetTitle` | `core/Piranha/Extend/Fields/PageField.cs` | 36-39 |
| `PageField.Task` | `core/Piranha/Extend/Fields/PageField.cs` | 45-60 |
| `PageField.GetPageAsync` | `core/Piranha/Extend/Fields/PageField.cs` | 67-74 |
| `PageField.GetHashCode` | `core/Piranha/Extend/Fields/PageField.cs` | 95-98 |
| `PageField.Equals` | `core/Piranha/Extend/Fields/PageField.cs` | 115-122 |
| `PostField.GetTitle` | `core/Piranha/Extend/Fields/PostField.cs` | 35-38 |
| `PostField.Task` | `core/Piranha/Extend/Fields/PostField.cs` | 44-59 |
| `PostField.GetPostAsync` | `core/Piranha/Extend/Fields/PostField.cs` | 66-73 |
| `PostField.GetHashCode` | `core/Piranha/Extend/Fields/PostField.cs` | 100-103 |
| `PostField.Equals` | `core/Piranha/Extend/Fields/PostField.cs` | 120-127 |
| `SelectField.GetTitle` | `core/Piranha/Extend/Fields/SelectField.cs` | 73-76 |
| `SelectField.Init` | `core/Piranha/Extend/Fields/SelectField.cs` | 79-82 |
| `SelectField.GetHashCode` | `core/Piranha/Extend/Fields/SelectField.cs` | 85-88 |
| `SelectField.Equals` | `core/Piranha/Extend/Fields/SelectField.cs` | 105-112 |
| `SelectField.GetEnumTitle` | `core/Piranha/Extend/Fields/SelectField.cs` | 152-169 |
| `SelectField.InitMetaData` | `core/Piranha/Extend/Fields/SelectField.cs` | 174-196 |
| `SelectFieldBase.GetTitle` | `core/Piranha/Extend/Fields/SelectFieldBase.cs` | 40-40 |
| `SelectFieldBase.Init` | `core/Piranha/Extend/Fields/SelectFieldBase.cs` | 46-46 |
| `SimpleField.GetTitle` | `core/Piranha/Extend/Fields/SimpleField.cs` | 25-39 |
| `SimpleField.GetHashCode` | `core/Piranha/Extend/Fields/SimpleField.cs` | 42-45 |
| `SimpleField.Equals` | `core/Piranha/Extend/Fields/SimpleField.cs` | 62-65 |
| `StringField.GetIndexedContent` | `core/Piranha/Extend/Fields/StringField.cs` | 38-41 |
| `TextField.GetIndexedContent` | `core/Piranha/Extend/Fields/TextField.cs` | 38-41 |
| `IField.GetTitle` | `core/Piranha/Extend/IField.cs` | 22-22 |
| `IMarkdown.Transform` | `core/Piranha/Extend/IMarkdown.cs` | 23-23 |
| `IModule.Init` | `core/Piranha/Extend/IModule.cs` | 51-51 |
| `ISearchable.GetIndexedContent` | `core/Piranha/Extend/ISearchable.cs` | 21-21 |
| `ISerializer.Serialize` | `core/Piranha/Extend/ISerializer.cs` | 23-23 |
| `ISerializer.Deserialize` | `core/Piranha/Extend/ISerializer.cs` | 30-30 |
| `AudioFieldSerializer.Serialize` | `core/Piranha/Extend/Serializers/AudioFieldSerializer.cs` | 21-28 |
| `AudioFieldSerializer.Deserialize` | `core/Piranha/Extend/Serializers/AudioFieldSerializer.cs` | 31-37 |
| `CheckBoxFieldSerializer.Serialize` | `core/Piranha/Extend/Serializers/CheckBoxFieldSerializer.cs` | 20-27 |
| `CheckBoxFieldSerializer.Deserialize` | `core/Piranha/Extend/Serializers/CheckBoxFieldSerializer.cs` | 30-36 |
| `ContentFieldSerializer.Serialize` | `core/Piranha/Extend/Serializers/ContentFieldSerializer.cs` | 21-28 |
| `ContentFieldSerializer.Deserialize` | `core/Piranha/Extend/Serializers/ContentFieldSerializer.cs` | 31-37 |
| `DataSelectFieldSerializer.Serialize` | `core/Piranha/Extend/Serializers/DataSelectFieldSerializer.cs` | 22-29 |
| `DataSelectFieldSerializer.Deserialize` | `core/Piranha/Extend/Serializers/DataSelectFieldSerializer.cs` | 32-50 |
| `DateFieldSerializer.Serialize` | `core/Piranha/Extend/Serializers/DateFieldSerializer.cs` | 21-32 |
| `DateFieldSerializer.Deserialize` | `core/Piranha/Extend/Serializers/DateFieldSerializer.cs` | 35-53 |
| `DocumentFieldSerializer.Serialize` | `core/Piranha/Extend/Serializers/DocumentFieldSerializer.cs` | 21-28 |
| `DocumentFieldSerializer.Deserialize` | `core/Piranha/Extend/Serializers/DocumentFieldSerializer.cs` | 31-37 |
| `ImageFieldSerializer.Serialize` | `core/Piranha/Extend/Serializers/ImageFieldSerializer.cs` | 21-28 |
| `ImageFieldSerializer.Deserialize` | `core/Piranha/Extend/Serializers/ImageFieldSerializer.cs` | 31-37 |
| `IntegerFieldSerializer.Serialize` | `core/Piranha/Extend/Serializers/IntegerFieldSerializer.cs` | 20-31 |
| `IntegerFieldSerializer.Deserialize` | `core/Piranha/Extend/Serializers/IntegerFieldSerializer.cs` | 34-52 |
| `MediaFieldSerializer.Serialize` | `core/Piranha/Extend/Serializers/MediaFieldSerializer.cs` | 21-28 |
| `MediaFieldSerializer.Deserialize` | `core/Piranha/Extend/Serializers/MediaFieldSerializer.cs` | 31-37 |
| `PageFieldSerializer.Serialize` | `core/Piranha/Extend/Serializers/PageFieldSerializer.cs` | 21-28 |
| `PageFieldSerializer.Deserialize` | `core/Piranha/Extend/Serializers/PageFieldSerializer.cs` | 31-37 |
| `PostFieldSerializer.Serialize` | `core/Piranha/Extend/Serializers/PostFieldSerializer.cs` | 21-28 |
| `PostFieldSerializer.Deserialize` | `core/Piranha/Extend/Serializers/PostFieldSerializer.cs` | 31-37 |
| `SelectFieldSerializer.Serialize` | `core/Piranha/Extend/Serializers/SelectFieldSerializer.cs` | 22-29 |
| `SelectFieldSerializer.Deserialize` | `core/Piranha/Extend/Serializers/SelectFieldSerializer.cs` | 32-50 |
| `StringFieldSerializer.Serialize` | `core/Piranha/Extend/Serializers/StringFieldSerializer.cs` | 20-27 |
| `StringFieldSerializer.Deserialize` | `core/Piranha/Extend/Serializers/StringFieldSerializer.cs` | 30-36 |
| `VideoFieldSerializer.Serialize` | `core/Piranha/Extend/Serializers/VideoFieldSerializer.cs` | 21-28 |
| `VideoFieldSerializer.Deserialize` | `core/Piranha/Extend/Serializers/VideoFieldSerializer.cs` | 31-37 |
| `PiranhaDistributedCacheExtensions.IServiceCollection` | `core/Piranha/Extensions/PiranhaDistributedCacheExtensions.cs` | 26-34 |
| `PiranhaDistributedCacheExtensions.PiranhaServiceBuilder` | `core/Piranha/Extensions/PiranhaDistributedCacheExtensions.cs` | 42-47 |
| `PiranhaExtensions.Add` | `core/Piranha/Extensions/PiranhaExtensions.cs` | 21-30 |
| `PiranhaExtensions.GetByGroupId` | `core/Piranha/Extensions/PiranhaExtensions.cs` | 37-40 |
| `PiranhaMemoryCacheExtensions.IServiceCollection` | `core/Piranha/Extensions/PiranhaMemoryCacheExtensions.cs` | 26-34 |
| `PiranhaMemoryCacheExtensions.PiranhaServiceBuilder` | `core/Piranha/Extensions/PiranhaMemoryCacheExtensions.cs` | 41-46 |
| `PiranhaStartupExtensions.IServiceCollection` | `core/Piranha/Extensions/PiranhaStartupExtensions.cs` | 18-31 |
| `IImageProcessor.GetSize` | `core/Piranha/IImageProcessor.cs` | 32-32 |
| `IImageProcessor.Crop` | `core/Piranha/IImageProcessor.cs` | 43-43 |
| `IImageProcessor.Scale` | `core/Piranha/IImageProcessor.cs` | 53-53 |
| `IImageProcessor.CropScale` | `core/Piranha/IImageProcessor.cs` | 64-64 |
| `IImageProcessor.AutoOrient` | `core/Piranha/IImageProcessor.cs` | 71-71 |
| `ISearch.Task` | `core/Piranha/ISearch.cs` | 44-44 |
| `IStorage.OpenAsync` | `core/Piranha/IStorage.cs` | 24-24 |
| `IStorage.GetPublicUrl` | `core/Piranha/IStorage.cs` | 32-32 |
| `IStorage.GetResourceName` | `core/Piranha/IStorage.cs` | 40-40 |
| `IStorageSession.GetAsync` | `core/Piranha/IStorageSession.cs` | 27-27 |
| `IStorageSession.PutAsync` | `core/Piranha/IStorageSession.cs` | 47-47 |
| `IStorageSession.DeleteAsync` | `core/Piranha/IStorageSession.cs` | 54-54 |
| `Content.CreateAsync` | `core/Piranha/Models/Content.cs` | 25-28 |
| `ContentType.Ensure` | `core/Piranha/Models/ContentType.cs` | 57-84 |
| `GenericPage.CreateAsync` | `core/Piranha/Models/GenericPage.cs` | 26-29 |
| `IRegionList.Clear` | `core/Piranha/Models/IRegionList.cs` | 36-36 |
| `IRegionList.Add` | `core/Piranha/Models/IRegionList.cs` | 42-42 |
| `MediaStructureItem.MediaStructureItem` | `core/Piranha/Models/MediaStructureItem.cs` | 39-42 |
| `PageType.Ensure` | `core/Piranha/Models/PageType.cs` | 55-76 |
| `Post.CreateAsync` | `core/Piranha/Models/Post.cs` | 26-29 |
| `PostType.Ensure` | `core/Piranha/Models/PostType.cs` | 43-65 |
| `RegionList.Add` | `core/Piranha/Models/RegionList.cs` | 39-49 |
| `SiteContent.CreateAsync` | `core/Piranha/Models/SiteContent.cs` | 26-29 |
| `SiteType.Ensure` | `core/Piranha/Models/SiteType.cs` | 19-41 |
| `SitemapItem.SitemapItem` | `core/Piranha/Models/SitemapItem.cs` | 106-109 |
| `SitemapItem.HasChild` | `core/Piranha/Models/SitemapItem.cs` | 117-127 |
| `Structure.GetBreadcrumb` | `core/Piranha/Models/Structure.cs` | 40-47 |
| `Structure.TThis` | `core/Piranha/Models/Structure.cs` | 57-84 |
| `Structure.GetBreadcrumbRecursive` | `core/Piranha/Models/Structure.cs` | 93-114 |
| `PiranhaServiceBuilder.PiranhaServiceBuilder` | `core/Piranha/PiranhaServiceBuilder.cs` | 34-37 |
| `IAliasRepository.GetAll` | `core/Piranha/Repositories/IAliasRepository.cs` | 22-22 |
| `IAliasRepository.GetById` | `core/Piranha/Repositories/IAliasRepository.cs` | 29-29 |
| `IAliasRepository.GetByAliasUrl` | `core/Piranha/Repositories/IAliasRepository.cs` | 37-37 |
| `IAliasRepository.GetByRedirectUrl` | `core/Piranha/Repositories/IAliasRepository.cs` | 45-45 |
| `IAliasRepository.Task` | `core/Piranha/Repositories/IAliasRepository.cs` | 58-58 |
| `IArchiveRepository.GetPostCount` | `core/Piranha/Repositories/IArchiveRepository.cs` | 25-25 |
| `IArchiveRepository.GetPosts` | `core/Piranha/Repositories/IArchiveRepository.cs` | 39-39 |
| `IContentGroupRepository.GetAllAsync` | `core/Piranha/Repositories/IContentGroupRepository.cs` | 21-21 |
| `IContentGroupRepository.GetByIdAsync` | `core/Piranha/Repositories/IContentGroupRepository.cs` | 28-28 |
| `IContentGroupRepository.Task` | `core/Piranha/Repositories/IContentGroupRepository.cs` | 41-41 |
| `IContentRepository.GetAll` | `core/Piranha/Repositories/IContentRepository.cs` | 23-23 |
| `IContentRepository.GetById` | `core/Piranha/Repositories/IContentRepository.cs` | 32-32 |
| `IContentRepository.GetAllCategories` | `core/Piranha/Repositories/IContentRepository.cs` | 39-39 |
| `IContentRepository.GetAllTags` | `core/Piranha/Repositories/IContentRepository.cs` | 46-46 |
| `IContentRepository.GetTranslationStatusById` | `core/Piranha/Repositories/IContentRepository.cs` | 54-54 |
| `IContentRepository.GetTranslationStatusByGroup` | `core/Piranha/Repositories/IContentRepository.cs` | 62-62 |
| `IContentRepository.Task` | `core/Piranha/Repositories/IContentRepository.cs` | 75-75 |
| `IContentTypeRepository.GetAll` | `core/Piranha/Repositories/IContentTypeRepository.cs` | 21-21 |
| `IContentTypeRepository.GetByGroup` | `core/Piranha/Repositories/IContentTypeRepository.cs` | 28-28 |
| `IContentTypeRepository.GetById` | `core/Piranha/Repositories/IContentTypeRepository.cs` | 35-35 |
| `IContentTypeRepository.Task` | `core/Piranha/Repositories/IContentTypeRepository.cs` | 48-48 |
| `ILanguageRepository.GetAll` | `core/Piranha/Repositories/ILanguageRespository.cs` | 21-21 |
| `ILanguageRepository.GetById` | `core/Piranha/Repositories/ILanguageRespository.cs` | 28-28 |
| `ILanguageRepository.GetDefault` | `core/Piranha/Repositories/ILanguageRespository.cs` | 34-34 |
| `ILanguageRepository.Task` | `core/Piranha/Repositories/ILanguageRespository.cs` | 47-47 |
| `IMediaRepository.GetAll` | `core/Piranha/Repositories/IMediaRepository.cs` | 22-22 |
| `IMediaRepository.CountAll` | `core/Piranha/Repositories/IMediaRepository.cs` | 29-29 |
| `IMediaRepository.GetAllFolders` | `core/Piranha/Repositories/IMediaRepository.cs` | 37-37 |
| `IMediaRepository.GetById` | `core/Piranha/Repositories/IMediaRepository.cs` | 51-51 |
| `IMediaRepository.GetFolderById` | `core/Piranha/Repositories/IMediaRepository.cs` | 58-58 |
| `IMediaRepository.GetStructure` | `core/Piranha/Repositories/IMediaRepository.cs` | 64-64 |
| `IMediaRepository.Task` | `core/Piranha/Repositories/IMediaRepository.cs` | 97-97 |
| `IPageRepository.GetAll` | `core/Piranha/Repositories/IPageRepository.cs` | 22-22 |
| `IPageRepository.GetAllBlogs` | `core/Piranha/Repositories/IPageRepository.cs` | 29-29 |
| `IPageRepository.GetAllDrafts` | `core/Piranha/Repositories/IPageRepository.cs` | 37-37 |
| `IPageRepository.GetAllComments` | `core/Piranha/Repositories/IPageRepository.cs` | 48-49 |
| `IPageRepository.GetAllPendingComments` | `core/Piranha/Repositories/IPageRepository.cs` | 58-59 |
| `IPageRepository.GetStartpage` | `core/Piranha/Repositories/IPageRepository.cs` | 67-67 |
| `IPageRepository.GetById` | `core/Piranha/Repositories/IPageRepository.cs` | 75-75 |
| `IPageRepository.GetByIds` | `core/Piranha/Repositories/IPageRepository.cs` | 83-83 |
| `IPageRepository.GetBySlug` | `core/Piranha/Repositories/IPageRepository.cs` | 92-92 |
| `IPageRepository.GetDraftById` | `core/Piranha/Repositories/IPageRepository.cs` | 100-100 |
| `IPageRepository.Move` | `core/Piranha/Repositories/IPageRepository.cs` | 110-110 |
| `IPageRepository.GetCommentById` | `core/Piranha/Repositories/IPageRepository.cs` | 117-117 |
| `IPageRepository.Save` | `core/Piranha/Repositories/IPageRepository.cs` | 124-124 |
| `IPageRepository.Delete` | `core/Piranha/Repositories/IPageRepository.cs` | 152-152 |
| `IPageRepository.Task` | `core/Piranha/Repositories/IPageRepository.cs` | 165-165 |
| `IPageTypeRepository.GetAll` | `core/Piranha/Repositories/IPageTypeRepository.cs` | 21-21 |
| `IPageTypeRepository.GetById` | `core/Piranha/Repositories/IPageTypeRepository.cs` | 28-28 |
| `IPageTypeRepository.Task` | `core/Piranha/Repositories/IPageTypeRepository.cs` | 41-41 |
| `IParamRepository.GetAll` | `core/Piranha/Repositories/IParamRepository.cs` | 21-21 |
| `IParamRepository.GetById` | `core/Piranha/Repositories/IParamRepository.cs` | 28-28 |
| `IParamRepository.GetByKey` | `core/Piranha/Repositories/IParamRepository.cs` | 35-35 |
| `IParamRepository.Task` | `core/Piranha/Repositories/IParamRepository.cs` | 48-48 |
| `IPostRepository.GetAll` | `core/Piranha/Repositories/IPostRepository.cs` | 24-24 |
| `IPostRepository.GetAllBySiteId` | `core/Piranha/Repositories/IPostRepository.cs` | 31-31 |
| `IPostRepository.GetAllCategories` | `core/Piranha/Repositories/IPostRepository.cs` | 38-38 |
| `IPostRepository.GetAllTags` | `core/Piranha/Repositories/IPostRepository.cs` | 45-45 |
| `IPostRepository.GetAllDrafts` | `core/Piranha/Repositories/IPostRepository.cs` | 53-53 |
| `IPostRepository.GetAllComments` | `core/Piranha/Repositories/IPostRepository.cs` | 63-64 |
| `IPostRepository.GetAllPendingComments` | `core/Piranha/Repositories/IPostRepository.cs` | 73-74 |
| `IPostRepository.GetById` | `core/Piranha/Repositories/IPostRepository.cs` | 82-82 |
| `IPostRepository.GetBySlug` | `core/Piranha/Repositories/IPostRepository.cs` | 91-91 |
| `IPostRepository.GetDraftById` | `core/Piranha/Repositories/IPostRepository.cs` | 99-99 |
| `IPostRepository.GetCount` | `core/Piranha/Repositories/IPostRepository.cs` | 106-106 |
| `IPostRepository.GetCategoryById` | `core/Piranha/Repositories/IPostRepository.cs` | 113-113 |
| `IPostRepository.GetCategoryBySlug` | `core/Piranha/Repositories/IPostRepository.cs` | 121-121 |
| `IPostRepository.GetTagById` | `core/Piranha/Repositories/IPostRepository.cs` | 128-128 |
| `IPostRepository.GetTagBySlug` | `core/Piranha/Repositories/IPostRepository.cs` | 136-136 |
| `IPostRepository.GetCommentById` | `core/Piranha/Repositories/IPostRepository.cs` | 143-143 |
| `IPostRepository.Task` | `core/Piranha/Repositories/IPostRepository.cs` | 189-189 |
| `IPostTypeRepository.GetAll` | `core/Piranha/Repositories/IPostTypeRepository.cs` | 21-21 |
| `IPostTypeRepository.GetById` | `core/Piranha/Repositories/IPostTypeRepository.cs` | 28-28 |
| `IPostTypeRepository.Task` | `core/Piranha/Repositories/IPostTypeRepository.cs` | 41-41 |
| `ISiteRepository.GetAll` | `core/Piranha/Repositories/ISiteRepository.cs` | 21-21 |
| `ISiteRepository.GetById` | `core/Piranha/Repositories/ISiteRepository.cs` | 28-28 |
| `ISiteRepository.GetByInternalId` | `core/Piranha/Repositories/ISiteRepository.cs` | 35-35 |
| `ISiteRepository.GetDefault` | `core/Piranha/Repositories/ISiteRepository.cs` | 41-41 |
| `ISiteRepository.GetContentById` | `core/Piranha/Repositories/ISiteRepository.cs` | 56-56 |
| `ISiteRepository.GetSitemap` | `core/Piranha/Repositories/ISiteRepository.cs` | 64-64 |
| `ISiteRepository.Task` | `core/Piranha/Repositories/ISiteRepository.cs` | 86-86 |
| `ISiteTypeRepository.GetAll` | `core/Piranha/Repositories/ISiteTypeRepository.cs` | 21-21 |
| `ISiteTypeRepository.GetById` | `core/Piranha/Repositories/ISiteTypeRepository.cs` | 28-28 |
| `ISiteTypeRepository.Task` | `core/Piranha/Repositories/ISiteTypeRepository.cs` | 41-41 |
| `AppBlockList.GetCategories` | `core/Piranha/Runtime/AppBlockList.cs` | 23-29 |
| `AppBlockList.GetByCategory` | `core/Piranha/Runtime/AppBlockList.cs` | 37-48 |
| `AppBlockList.AppBlock` | `core/Piranha/Runtime/AppBlockList.cs` | 57-125 |
| `AppDataList.Register` | `core/Piranha/Runtime/AppDataList.cs` | 26-42 |
| `AppDataList.UnRegister` | `core/Piranha/Runtime/AppDataList.cs` | 48-55 |
| `AppDataList.GetEnumerator` | `core/Piranha/Runtime/AppDataList.cs` | 93-96 |
| `AppDataList.IEnumerator` | `core/Piranha/Runtime/AppDataList.cs` | 102-105 |
| `AppDataList.TItem` | `core/Piranha/Runtime/AppDataList.cs` | 114-117 |
| `AppFieldList.AppField` | `core/Piranha/Runtime/AppFieldList.cs` | 35-47 |
| `AppFieldList.RegisterSelect` | `core/Piranha/Runtime/AppFieldList.cs` | 52-58 |
| `AppFieldList.RegisterDataSelect` | `core/Piranha/Runtime/AppFieldList.cs` | 64-70 |
| `AppInitMethod.Task` | `core/Piranha/Runtime/AppInitMethod.cs` | 33-49 |
| `AppMethod.Task` | `core/Piranha/Runtime/AppMethod.cs` | 39-56 |
| `AppModuleList.T` | `core/Piranha/Runtime/AppModuleList.cs` | 22-27 |
| `AppModuleList.AppModule` | `core/Piranha/Runtime/AppModuleList.cs` | 36-41 |
| `CachedList.Init` | `core/Piranha/Runtime/CachedList.cs` | 21-40 |
| `CachedList.T` | `core/Piranha/Runtime/CachedList.cs` | 47-50 |
| `ServiceHooks.RegisterOnLoad` | `core/Piranha/Runtime/HookManager.cs` | 28-31 |
| `ServiceHooks.RegisterOnBeforeSave` | `core/Piranha/Runtime/HookManager.cs` | 38-41 |
| `ServiceHooks.RegisterOnAfterSave` | `core/Piranha/Runtime/HookManager.cs` | 48-51 |
| `ServiceHooks.RegisterOnBeforeDelete` | `core/Piranha/Runtime/HookManager.cs` | 58-61 |
| `ServiceHooks.RegisterOnAfterDelete` | `core/Piranha/Runtime/HookManager.cs` | 68-71 |
| `ServiceHooks.Clear` | `core/Piranha/Runtime/HookManager.cs` | 76-79 |
| `ValidationServiceHooks.RegisterOnValidate` | `core/Piranha/Runtime/HookManager.cs` | 91-94 |
| `SitemapServiceHooks.RegisterOnLoad` | `core/Piranha/Runtime/HookManager.cs` | 105-108 |
| `SitemapServiceHooks.RegisterOnInvalidate` | `core/Piranha/Runtime/HookManager.cs` | 115-118 |
| `HookManager.Clear` | `core/Piranha/Runtime/HookManager.cs` | 218-244 |
| `HookManager.RegisterOnLoad` | `core/Piranha/Runtime/HookManager.cs` | 252-259 |
| `HookManager.RegisterOnBeforeSave` | `core/Piranha/Runtime/HookManager.cs` | 266-273 |
| `HookManager.RegisterOnValidate` | `core/Piranha/Runtime/HookManager.cs` | 280-287 |
| `HookManager.RegisterOnAfterSave` | `core/Piranha/Runtime/HookManager.cs` | 294-301 |
| `HookManager.RegisterOnBeforeDelete` | `core/Piranha/Runtime/HookManager.cs` | 308-315 |
| `HookManager.RegisterOnAfterDelete` | `core/Piranha/Runtime/HookManager.cs` | 322-329 |
| `HookManager.OnLoad` | `core/Piranha/Runtime/HookManager.cs` | 335-346 |
| `HookManager.OnBeforeSave` | `core/Piranha/Runtime/HookManager.cs` | 352-363 |
| `HookManager.OnValidate` | `core/Piranha/Runtime/HookManager.cs` | 369-380 |
| `HookManager.OnAfterSave` | `core/Piranha/Runtime/HookManager.cs` | 386-397 |
| `HookManager.OnBeforeDelete` | `core/Piranha/Runtime/HookManager.cs` | 403-414 |
| `HookManager.OnAfterDelete` | `core/Piranha/Runtime/HookManager.cs` | 420-432 |
| `MediaTypeList.MediaTypeList` | `core/Piranha/Runtime/MediaManager.cs` | 49-52 |
| `MediaTypeList.Add` | `core/Piranha/Runtime/MediaManager.cs` | 60-68 |
| `MediaTypeList.ContainsExtension` | `core/Piranha/Runtime/MediaManager.cs` | 75-78 |
| `MediaManager.IsSupported` | `core/Piranha/Runtime/MediaManager.cs` | 116-125 |
| `MediaManager.MediaType` | `core/Piranha/Runtime/MediaManager.cs` | 133-160 |
| `MediaManager.GetContentType` | `core/Piranha/Runtime/MediaManager.cs` | 168-196 |
| `MediaManager.MediaTypeItem` | `core/Piranha/Runtime/MediaManager.cs` | 203-231 |
| `SerializerManager.SerializerManager` | `core/Piranha/Runtime/SerializerManager.cs` | 42-45 |
| `SerializerManager.Register` | `core/Piranha/Runtime/SerializerManager.cs` | 51-54 |
| `SerializerManager.UnRegister` | `core/Piranha/Runtime/SerializerManager.cs` | 59-62 |
| `PermissionManager.GetModules` | `core/Piranha/Security/PermissionManager.cs` | 39-42 |
| `PermissionManager.GetPermissions` | `core/Piranha/Security/PermissionManager.cs` | 58-70 |
| `PermissionManager.GetPublicPermissions` | `core/Piranha/Security/PermissionManager.cs` | 76-88 |
| `Permission.All` | `core/Piranha/Security/Permissions.cs` | 21-28 |
| `IAliasService.GetAllAsync` | `core/Piranha/Services/IAliasService.cs` | 22-22 |
| `IAliasService.GetByIdAsync` | `core/Piranha/Services/IAliasService.cs` | 29-29 |
| `IAliasService.GetByAliasUrlAsync` | `core/Piranha/Services/IAliasService.cs` | 37-37 |
| `IAliasService.GetByRedirectUrlAsync` | `core/Piranha/Services/IAliasService.cs` | 45-45 |
| `IAliasService.Task` | `core/Piranha/Services/IAliasService.cs` | 64-64 |
| `IArchiveService.GetByIdAsync` | `core/Piranha/Services/IArchiveService.cs` | 45-47 |
| `IContentFactory.CreateAsync` | `core/Piranha/Services/IContentFactory.cs` | 23-23 |
| `IContentFactory.CreateDynamicRegionAsync` | `core/Piranha/Services/IContentFactory.cs` | 32-32 |
| `IContentFactory.CreateBlockAsync` | `core/Piranha/Services/IContentFactory.cs` | 40-40 |
| `IContentFactory.InitAsync` | `core/Piranha/Services/IContentFactory.cs` | 49-49 |
| `IContentFactory.InitManagerAsync` | `core/Piranha/Services/IContentFactory.cs` | 58-58 |
| `IContentFactory.InitDynamicAsync` | `core/Piranha/Services/IContentFactory.cs` | 67-67 |
| `IContentFactory.InitDynamicManagerAsync` | `core/Piranha/Services/IContentFactory.cs` | 76-76 |
| `IContentFactory.InitFieldAsync` | `core/Piranha/Services/IContentFactory.cs` | 84-84 |
| `IContentGroupService.GetAllAsync` | `core/Piranha/Services/IContentGroupService.cs` | 21-21 |
| `IContentGroupService.GetByIdAsync` | `core/Piranha/Services/IContentGroupService.cs` | 28-28 |
| `IContentGroupService.Task` | `core/Piranha/Services/IContentGroupService.cs` | 47-47 |
| `IContentService.CreateAsync` | `core/Piranha/Services/IContentService.cs` | 22-22 |
| `IContentService.GetAllAsync` | `core/Piranha/Services/IContentService.cs` | 41-41 |
| `IContentService.GetByIdAsync` | `core/Piranha/Services/IContentService.cs` | 58-58 |
| `IContentService.GetAllCategoriesAsync` | `core/Piranha/Services/IContentService.cs` | 65-65 |
| `IContentService.GetAllTagsAsync` | `core/Piranha/Services/IContentService.cs` | 72-72 |
| `IContentService.GetTranslationStatusByIdAsync` | `core/Piranha/Services/IContentService.cs` | 80-80 |
| `IContentService.GetTranslationStatusByGroupAsync` | `core/Piranha/Services/IContentService.cs` | 88-88 |
| `IContentService.Task` | `core/Piranha/Services/IContentService.cs` | 107-107 |
| `IContentTypeService.GetAllAsync` | `core/Piranha/Services/IContentTypeService.cs` | 21-21 |
| `IContentTypeService.GetByIdAsync` | `core/Piranha/Services/IContentTypeService.cs` | 28-28 |
| `IContentTypeService.GetByGroupAsync` | `core/Piranha/Services/IContentTypeService.cs` | 35-35 |
| `IContentTypeService.Task` | `core/Piranha/Services/IContentTypeService.cs` | 60-60 |
| `ILanguageService.GetAllAsync` | `core/Piranha/Services/ILanguageService.cs` | 21-21 |
| `ILanguageService.GetByIdAsync` | `core/Piranha/Services/ILanguageService.cs` | 28-28 |
| `ILanguageService.GetDefaultAsync` | `core/Piranha/Services/ILanguageService.cs` | 34-34 |
| `ILanguageService.Task` | `core/Piranha/Services/ILanguageService.cs` | 53-53 |
| `IMediaService.GetAllByFolderIdAsync` | `core/Piranha/Services/IMediaService.cs` | 22-22 |
| `IMediaService.CountFolderItemsAsync` | `core/Piranha/Services/IMediaService.cs` | 29-29 |
| `IMediaService.GetAllFoldersAsync` | `core/Piranha/Services/IMediaService.cs` | 37-37 |
| `IMediaService.GetByIdAsync` | `core/Piranha/Services/IMediaService.cs` | 51-51 |
| `IMediaService.GetFolderByIdAsync` | `core/Piranha/Services/IMediaService.cs` | 58-58 |
| `IMediaService.GetStructureAsync` | `core/Piranha/Services/IMediaService.cs` | 64-64 |
| `IMediaService.EnsureVersion` | `core/Piranha/Services/IMediaService.cs` | 101-101 |
| `IMediaService.EnsureVersionAsync` | `core/Piranha/Services/IMediaService.cs` | 113-113 |
| `IMediaService.Task` | `core/Piranha/Services/IMediaService.cs` | 137-137 |
| `IPageService.CreateAsync` | `core/Piranha/Services/IPageService.cs` | 21-21 |
| `IPageService.CopyAsync` | `core/Piranha/Services/IPageService.cs` | 28-28 |
| `IPageService.GetAllAsync` | `core/Piranha/Services/IPageService.cs` | 46-46 |
| `IPageService.GetAllBlogsAsync` | `core/Piranha/Services/IPageService.cs` | 60-60 |
| `IPageService.GetAllDraftsAsync` | `core/Piranha/Services/IPageService.cs` | 68-68 |
| `IPageService.GetAllCommentsAsync` | `core/Piranha/Services/IPageService.cs` | 79-80 |
| `IPageService.GetAllPendingCommentsAsync` | `core/Piranha/Services/IPageService.cs` | 90-91 |
| `IPageService.GetStartpageAsync` | `core/Piranha/Services/IPageService.cs` | 106-106 |
| `IPageService.GetByIdsAsync` | `core/Piranha/Services/IPageService.cs` | 120-120 |
| `IPageService.GetByIdAsync` | `core/Piranha/Services/IPageService.cs` | 127-127 |
| `IPageService.GetBySlugAsync` | `core/Piranha/Services/IPageService.cs` | 144-144 |
| `IPageService.GetIdBySlugAsync` | `core/Piranha/Services/IPageService.cs` | 152-152 |
| `IPageService.GetDraftByIdAsync` | `core/Piranha/Services/IPageService.cs` | 167-167 |
| `IPageService.GetCommentByIdAsync` | `core/Piranha/Services/IPageService.cs` | 183-183 |
| `IPageService.Task` | `core/Piranha/Services/IPageService.cs` | 233-233 |
| `IPageTypeService.GetAllAsync` | `core/Piranha/Services/IPageTypeService.cs` | 21-21 |
| `IPageTypeService.GetByIdAsync` | `core/Piranha/Services/IPageTypeService.cs` | 28-28 |
| `IPageTypeService.Task` | `core/Piranha/Services/IPageTypeService.cs` | 53-53 |
| `IParamService.GetAllAsync` | `core/Piranha/Services/IParamService.cs` | 21-21 |
| `IParamService.GetByIdAsync` | `core/Piranha/Services/IParamService.cs` | 28-28 |
| `IParamService.GetByKeyAsync` | `core/Piranha/Services/IParamService.cs` | 35-35 |
| `IParamService.Task` | `core/Piranha/Services/IParamService.cs` | 54-54 |
| `IPostService.CreateAsync` | `core/Piranha/Services/IPostService.cs` | 21-21 |
| `IPostService.GetAllBySiteIdAsync` | `core/Piranha/Services/IPostService.cs` | 53-53 |
| `IPostService.GetAllAsync` | `core/Piranha/Services/IPostService.cs` | 69-69 |
| `IPostService.GetAllCategoriesAsync` | `core/Piranha/Services/IPostService.cs` | 76-76 |
| `IPostService.GetAllTagsAsync` | `core/Piranha/Services/IPostService.cs` | 83-83 |
| `IPostService.GetAllDraftsAsync` | `core/Piranha/Services/IPostService.cs` | 91-91 |
| `IPostService.GetAllCommentsAsync` | `core/Piranha/Services/IPostService.cs` | 102-103 |
| `IPostService.GetAllPendingCommentsAsync` | `core/Piranha/Services/IPostService.cs` | 113-114 |
| `IPostService.GetCountAsync` | `core/Piranha/Services/IPostService.cs` | 121-121 |
| `IPostService.GetByIdAsync` | `core/Piranha/Services/IPostService.cs` | 136-136 |
| `IPostService.GetDraftByIdAsync` | `core/Piranha/Services/IPostService.cs` | 151-151 |
| `IPostService.GetBySlugAsync` | `core/Piranha/Services/IPostService.cs` | 187-187 |
| `IPostService.GetCategoryByIdAsync` | `core/Piranha/Services/IPostService.cs` | 194-194 |
| `IPostService.GetCategoryBySlugAsync` | `core/Piranha/Services/IPostService.cs` | 202-202 |
| `IPostService.GetTagByIdAsync` | `core/Piranha/Services/IPostService.cs` | 209-209 |
| `IPostService.GetTagBySlugAsync` | `core/Piranha/Services/IPostService.cs` | 217-217 |
| `IPostService.GetCommentByIdAsync` | `core/Piranha/Services/IPostService.cs` | 224-224 |
| `IPostService.Task` | `core/Piranha/Services/IPostService.cs` | 274-274 |
| `IPostTypeService.GetAllAsync` | `core/Piranha/Services/IPostTypeService.cs` | 21-21 |
| `IPostTypeService.GetByIdAsync` | `core/Piranha/Services/IPostTypeService.cs` | 28-28 |
| `IPostTypeService.Task` | `core/Piranha/Services/IPostTypeService.cs` | 53-53 |
| `ISiteService.GetAllAsync` | `core/Piranha/Services/ISiteService.cs` | 21-21 |
| `ISiteService.GetByIdAsync` | `core/Piranha/Services/ISiteService.cs` | 28-28 |
| `ISiteService.GetByInternalIdAsync` | `core/Piranha/Services/ISiteService.cs` | 35-35 |
| `ISiteService.GetByHostnameAsync` | `core/Piranha/Services/ISiteService.cs` | 42-42 |
| `ISiteService.GetDefaultAsync` | `core/Piranha/Services/ISiteService.cs` | 48-48 |
| `ISiteService.GetContentByIdAsync` | `core/Piranha/Services/ISiteService.cs` | 63-63 |
| `ISiteService.GetSitemapAsync` | `core/Piranha/Services/ISiteService.cs` | 71-71 |
| `ISiteService.CreateContentAsync` | `core/Piranha/Services/ISiteService.cs` | 93-93 |
| `ISiteService.Task` | `core/Piranha/Services/ISiteService.cs` | 119-119 |
| `ISiteTypeService.GetAllAsync` | `core/Piranha/Services/ISiteTypeService.cs` | 21-21 |
| `ISiteTypeService.GetByIdAsync` | `core/Piranha/Services/ISiteTypeService.cs` | 28-28 |
| `ISiteTypeService.Task` | `core/Piranha/Services/ISiteTypeService.cs` | 53-53 |
| `AliasService.AliasService` | `core/Piranha/Services/Internal/AliasService.cs` | 36-45 |
| `AliasService.GetAllAsync` | `core/Piranha/Services/Internal/AliasService.cs` | 52-68 |
| `AliasService.GetByIdAsync` | `core/Piranha/Services/Internal/AliasService.cs` | 75-86 |
| `AliasService.GetByAliasUrlAsync` | `core/Piranha/Services/Internal/AliasService.cs` | 94-124 |
| `AliasService.GetByRedirectUrlAsync` | `core/Piranha/Services/Internal/AliasService.cs` | 132-143 |
| `AliasService.Task` | `core/Piranha/Services/Internal/AliasService.cs` | 240-247 |
| `AliasService.GetAliasUrls` | `core/Piranha/Services/Internal/AliasService.cs` | 252-272 |
| `ArchiveService.ArchiveService` | `core/Piranha/Services/Internal/ArchiveService.cs` | 28-33 |
| `ArchiveService.GetByIdAsync` | `core/Piranha/Services/Internal/ArchiveService.cs` | 67-122 |
| `ContentFactory.ContentFactory` | `core/Piranha/Services/Internal/ContentFactory.cs` | 31-34 |
| `ContentFactory.CreateAsync` | `core/Piranha/Services/Internal/ContentFactory.cs` | 42-49 |
| `ContentFactory.CreateBlockAsync` | `core/Piranha/Services/Internal/ContentFactory.cs` | 78-102 |
| `ContentFactory.CreateDynamicModelAsync` | `core/Piranha/Services/Internal/ContentFactory.cs` | 110-150 |
| `ContentFactory.CreateModelAsync` | `core/Piranha/Services/Internal/ContentFactory.cs` | 158-205 |
| `ContentFactory.InitDynamicManagerAsync` | `core/Piranha/Services/Internal/ContentFactory.cs` | 226-229 |
| `ContentFactory.InitDynamicAsync` | `core/Piranha/Services/Internal/ContentFactory.cs` | 239-281 |
| `ContentFactory.InitManagerAsync` | `core/Piranha/Services/Internal/ContentFactory.cs` | 302-305 |
| `ContentFactory.InitAsync` | `core/Piranha/Services/Internal/ContentFactory.cs` | 329-378 |
| `ContentFactory.Task` | `core/Piranha/Services/Internal/ContentFactory.cs` | 452-479 |
| `ContentFactory.CreateDynamicRegionAsync` | `core/Piranha/Services/Internal/ContentFactory.cs` | 489-522 |
| `ContentFactory.CreateRegionAsync` | `core/Piranha/Services/Internal/ContentFactory.cs` | 533-571 |
| `ContentFactory.CreateField` | `core/Piranha/Services/Internal/ContentFactory.cs` | 578-587 |
| `ContentFactory.InitFieldAsync` | `core/Piranha/Services/Internal/ContentFactory.cs` | 596-605 |
| `ContentGroupService.ContentGroupService` | `core/Piranha/Services/Internal/ContentGroupService.cs` | 29-37 |
| `ContentGroupService.GetAllAsync` | `core/Piranha/Services/Internal/ContentGroupService.cs` | 43-47 |
| `ContentGroupService.GetByIdAsync` | `core/Piranha/Services/Internal/ContentGroupService.cs` | 54-63 |
| `ContentGroupService.Task` | `core/Piranha/Services/Internal/ContentGroupService.cs` | 106-118 |
| `ContentGroupService.GetGroups` | `core/Piranha/Services/Internal/ContentGroupService.cs` | 123-138 |
| `ContentService.ContentService` | `core/Piranha/Services/Internal/ContentService.cs` | 34-45 |
| `ContentService.CreateAsync` | `core/Piranha/Services/Internal/ContentService.cs` | 52-68 |
| `ContentService.GetAllAsync` | `core/Piranha/Services/Internal/ContentService.cs` | 90-105 |
| `ContentService.GetByIdAsync` | `core/Piranha/Services/Internal/ContentService.cs` | 125-179 |
| `ContentService.GetAllCategoriesAsync` | `core/Piranha/Services/Internal/ContentService.cs` | 186-189 |
| `ContentService.GetAllTagsAsync` | `core/Piranha/Services/Internal/ContentService.cs` | 196-199 |
| `ContentService.GetTranslationStatusByIdAsync` | `core/Piranha/Services/Internal/ContentService.cs` | 207-210 |
| `ContentService.GetTranslationStatusByGroupAsync` | `core/Piranha/Services/Internal/ContentService.cs` | 218-221 |
| `ContentService.Task` | `core/Piranha/Services/Internal/ContentService.cs` | 369-376 |
| `ContentTypeService.ContentTypeService` | `core/Piranha/Services/Internal/ContentTypeService.cs` | 29-37 |
| `ContentTypeService.GetAllAsync` | `core/Piranha/Services/Internal/ContentTypeService.cs` | 43-47 |
| `ContentTypeService.GetByGroupAsync` | `core/Piranha/Services/Internal/ContentTypeService.cs` | 54-63 |
| `ContentTypeService.GetByIdAsync` | `core/Piranha/Services/Internal/ContentTypeService.cs` | 70-79 |
| `ContentTypeService.Task` | `core/Piranha/Services/Internal/ContentTypeService.cs` | 154-171 |
| `ContentTypeService.GetTypes` | `core/Piranha/Services/Internal/ContentTypeService.cs` | 176-191 |
| `LanguageService.LanguageService` | `core/Piranha/Services/Internal/LanguageService.cs` | 29-37 |
| `LanguageService.GetAllAsync` | `core/Piranha/Services/Internal/LanguageService.cs` | 43-47 |
| `LanguageService.GetByIdAsync` | `core/Piranha/Services/Internal/LanguageService.cs` | 54-63 |
| `LanguageService.GetDefaultAsync` | `core/Piranha/Services/Internal/LanguageService.cs` | 69-78 |
| `LanguageService.Task` | `core/Piranha/Services/Internal/LanguageService.cs` | 147-159 |
| `LanguageService.GetLanguages` | `core/Piranha/Services/Internal/LanguageService.cs` | 164-179 |
| `MediaService.MediaService` | `core/Piranha/Services/Internal/MediaService.cs` | 37-44 |
| `MediaService._getFast` | `core/Piranha/Services/Internal/MediaService.cs` | 47-66 |
| `MediaService.GetAllByFolderIdAsync` | `core/Piranha/Services/Internal/MediaService.cs` | 73-76 |
| `MediaService.CountFolderItemsAsync` | `core/Piranha/Services/Internal/MediaService.cs` | 79-79 |
| `MediaService.GetAllFoldersAsync` | `core/Piranha/Services/Internal/MediaService.cs` | 87-102 |
| `MediaService.GetByIdAsync` | `core/Piranha/Services/Internal/MediaService.cs` | 126-129 |
| `MediaService.GetFolderByIdAsync` | `core/Piranha/Services/Internal/MediaService.cs` | 136-146 |
| `MediaService.GetStructureAsync` | `core/Piranha/Services/Internal/MediaService.cs` | 152-166 |
| `MediaService.EnsureVersion` | `core/Piranha/Services/Internal/MediaService.cs` | 340-343 |
| `MediaService.EnsureVersionAsync` | `core/Piranha/Services/Internal/MediaService.cs` | 360-457 |
| `MediaService.Task` | `core/Piranha/Services/Internal/MediaService.cs` | 614-620 |
| `MediaService.GetResourceName` | `core/Piranha/Services/Internal/MediaService.cs` | 630-667 |
| `MediaService.GetPublicUrl` | `core/Piranha/Services/Internal/MediaService.cs` | 677-691 |
| `PageService.PageService` | `core/Piranha/Services/Internal/PageService.cs` | 38-52 |
| `PageService.CreateAsync` | `core/Piranha/Services/Internal/PageService.cs` | 58-79 |
| `PageService.CopyAsync` | `core/Piranha/Services/Internal/PageService.cs` | 86-99 |
| `PageService.GetAllAsync` | `core/Piranha/Services/Internal/PageService.cs` | 146-162 |
| `PageService.GetAllBlogsAsync` | `core/Piranha/Services/Internal/PageService.cs` | 179-195 |
| `PageService.GetAllDraftsAsync` | `core/Piranha/Services/Internal/PageService.cs` | 203-206 |
| `PageService.GetAllPendingCommentsAsync` | `core/Piranha/Services/Internal/PageService.cs` | 231-235 |
| `PageService.GetStartpageAsync` | `core/Piranha/Services/Internal/PageService.cs` | 253-290 |
| `PageService.GetByIdAsync` | `core/Piranha/Services/Internal/PageService.cs` | 307-310 |
| `PageService.GetByIdsAsync` | `core/Piranha/Services/Internal/PageService.cs` | 317-382 |
| `PageService.GetBySlugAsync` | `core/Piranha/Services/Internal/PageService.cs` | 403-446 |
| `PageService.GetIdBySlugAsync` | `core/Piranha/Services/Internal/PageService.cs` | 454-471 |
| `PageService.GetDraftByIdAsync` | `core/Piranha/Services/Internal/PageService.cs` | 489-496 |
| `PageService.GetCommentByIdAsync` | `core/Piranha/Services/Internal/PageService.cs` | 535-538 |
| `PageService.GetAllCommentsAsync` | `core/Piranha/Services/Internal/PageService.cs` | 567-603 |
| `PageService.MapOriginalAsync` | `core/Piranha/Services/Internal/PageService.cs` | 908-955 |
| `PageService.EnsureSiteIdAsync` | `core/Piranha/Services/Internal/PageService.cs` | 963-975 |
| `PageService.Task` | `core/Piranha/Services/Internal/PageService.cs` | 1051-1068 |
| `PageService.IsPublished` | `core/Piranha/Services/Internal/PageService.cs` | 1075-1078 |
| `PageService.IsScheduled` | `core/Piranha/Services/Internal/PageService.cs` | 1085-1088 |
| `PageTypeService.PageTypeService` | `core/Piranha/Services/Internal/PageTypeService.cs` | 28-36 |
| `PageTypeService.GetAllAsync` | `core/Piranha/Services/Internal/PageTypeService.cs` | 42-46 |
| `PageTypeService.GetByIdAsync` | `core/Piranha/Services/Internal/PageTypeService.cs` | 53-62 |
| `PageTypeService.Task` | `core/Piranha/Services/Internal/PageTypeService.cs` | 123-140 |
| `PageTypeService.GetTypes` | `core/Piranha/Services/Internal/PageTypeService.cs` | 145-160 |
| `ParamService.ParamService` | `core/Piranha/Services/Internal/ParamService.cs` | 28-36 |
| `ParamService.GetAllAsync` | `core/Piranha/Services/Internal/ParamService.cs` | 42-45 |
| `ParamService.GetByIdAsync` | `core/Piranha/Services/Internal/ParamService.cs` | 52-63 |
| `ParamService.GetByKeyAsync` | `core/Piranha/Services/Internal/ParamService.cs` | 70-86 |
| `ParamService.Task` | `core/Piranha/Services/Internal/ParamService.cs` | 172-179 |
| `PostService.PostService` | `core/Piranha/Services/Internal/PostService.cs` | 40-55 |
| `PostService.CreateAsync` | `core/Piranha/Services/Internal/PostService.cs` | 61-82 |
| `PostService.GetAllBySiteIdAsync` | `core/Piranha/Services/Internal/PostService.cs` | 145-162 |
| `PostService.GetAllAsync` | `core/Piranha/Services/Internal/PostService.cs` | 181-191 |
| `PostService.GetAllCategoriesAsync` | `core/Piranha/Services/Internal/PostService.cs` | 198-201 |
| `PostService.GetAllTagsAsync` | `core/Piranha/Services/Internal/PostService.cs` | 208-211 |
| `PostService.GetAllDraftsAsync` | `core/Piranha/Services/Internal/PostService.cs` | 219-222 |
| `PostService.GetAllPendingCommentsAsync` | `core/Piranha/Services/Internal/PostService.cs` | 246-250 |
| `PostService.GetCountAsync` | `core/Piranha/Services/Internal/PostService.cs` | 257-260 |
| `PostService.GetBySlugAsync` | `core/Piranha/Services/Internal/PostService.cs` | 334-376 |
| `PostService.GetDraftByIdAsync` | `core/Piranha/Services/Internal/PostService.cs` | 394-405 |
| `PostService.GetCategoryBySlugAsync` | `core/Piranha/Services/Internal/PostService.cs` | 413-434 |
| `PostService.GetCategoryByIdAsync` | `core/Piranha/Services/Internal/PostService.cs` | 441-455 |
| `PostService.GetTagBySlugAsync` | `core/Piranha/Services/Internal/PostService.cs` | 463-484 |
| `PostService.GetTagByIdAsync` | `core/Piranha/Services/Internal/PostService.cs` | 491-505 |
| `PostService.GetCommentByIdAsync` | `core/Piranha/Services/Internal/PostService.cs` | 512-515 |
| `PostService.GetAllCommentsAsync` | `core/Piranha/Services/Internal/PostService.cs` | 564-600 |
| `PostService.GetByIdAsync` | `core/Piranha/Services/Internal/PostService.cs` | 871-912 |
| `PostService.EnsureSiteIdAsync` | `core/Piranha/Services/Internal/PostService.cs` | 920-932 |
| `PostService.Task` | `core/Piranha/Services/Internal/PostService.cs` | 1001-1009 |
| `PostService.IsPublished` | `core/Piranha/Services/Internal/PostService.cs` | 1016-1019 |
| `PostService.IsScheduled` | `core/Piranha/Services/Internal/PostService.cs` | 1026-1029 |
| `PostTypeService.PostTypeService` | `core/Piranha/Services/Internal/PostTypeService.cs` | 28-36 |
| `PostTypeService.GetAllAsync` | `core/Piranha/Services/Internal/PostTypeService.cs` | 42-46 |
| `PostTypeService.GetByIdAsync` | `core/Piranha/Services/Internal/PostTypeService.cs` | 53-62 |
| `PostTypeService.Task` | `core/Piranha/Services/Internal/PostTypeService.cs` | 123-140 |
| `PostTypeService.GetTypes` | `core/Piranha/Services/Internal/PostTypeService.cs` | 145-160 |
| `SiteService.SiteService` | `core/Piranha/Services/Internal/SiteService.cs` | 40-50 |
| `SiteService.GetAllAsync` | `core/Piranha/Services/Internal/SiteService.cs` | 56-71 |
| `SiteService.GetByIdAsync` | `core/Piranha/Services/Internal/SiteService.cs` | 78-94 |
| `SiteService.GetByInternalIdAsync` | `core/Piranha/Services/Internal/SiteService.cs` | 101-122 |
| `SiteService.GetByHostnameAsync` | `core/Piranha/Services/Internal/SiteService.cs` | 129-175 |
| `SiteService.GetDefaultAsync` | `core/Piranha/Services/Internal/SiteService.cs` | 181-197 |
| `SiteService.GetContentByIdAsync` | `core/Piranha/Services/Internal/SiteService.cs` | 215-241 |
| `SiteService.GetSitemapAsync` | `core/Piranha/Services/Internal/SiteService.cs` | 249-282 |
| `SiteService.CreateContentAsync` | `core/Piranha/Services/Internal/SiteService.cs` | 389-403 |
| `SiteService.Task` | `core/Piranha/Services/Internal/SiteService.cs` | 553-559 |
| `SiteTypeService.SiteTypeService` | `core/Piranha/Services/Internal/SiteTypeService.cs` | 28-36 |
| `SiteTypeService.GetAllAsync` | `core/Piranha/Services/Internal/SiteTypeService.cs` | 42-46 |
| `SiteTypeService.GetByIdAsync` | `core/Piranha/Services/Internal/SiteTypeService.cs` | 53-62 |
| `SiteTypeService.Task` | `core/Piranha/Services/Internal/SiteTypeService.cs` | 123-140 |
| `SiteTypeService.GetTypes` | `core/Piranha/Services/Internal/SiteTypeService.cs` | 145-160 |
| `Utils.Subset` | `core/Piranha/Utils.cs` | 36-50 |
| `Utils.GenerateSlug` | `core/Piranha/Utils.cs` | 58-725 |
| `Utils.GenerateInternalId` | `core/Piranha/Utils.cs` | 732-736 |
| `Utils.GenerateETag` | `core/Piranha/Utils.cs` | 744-754 |
| `Utils.GenerateGravatarUrl` | `core/Piranha/Utils.cs` | 762-776 |
| `Utils.FormatByteSize` | `core/Piranha/Utils.cs` | 783-798 |
| `Utils.FirstParagraph` | `core/Piranha/Utils.cs` | 831-837 |
| `Utils.GetAssemblyVersion` | `core/Piranha/Utils.cs` | 844-849 |
| `Utils.GetAssemblyVersionHash` | `core/Piranha/Utils.cs` | 856-859 |
| `Utils.IsPreRelease` | `core/Piranha/Utils.cs` | 866-871 |
| `Utils.T` | `core/Piranha/Utils.cs` | 879-900 |
| `Utils.GetPropertyValue` | `core/Piranha/Utils.cs` | 910-919 |
| `Utils.SetPropertyValue` | `core/Piranha/Utils.cs` | 929-937 |
| `Utils.AppMethod` | `core/Piranha/Utils.cs` | 945-964 |
| `Utils.GetFieldSettings` | `core/Piranha/Utils.cs` | 971-1001 |

## `core/Piranha.AspNetCore`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `PiranhaHtmlExtensions` | `core/Piranha.AspNetCore/Extensions/PiranhaHtmlExtensions.cs` | 21-129 | 109 | 7 |
| `PiranhaSecurityExtensions` | `core/Piranha.AspNetCore/Extensions/PiranhaSecurityExtensions.cs` | 24-99 | 76 | 3 |
| `PiranhaStartupExtensions` | `core/Piranha.AspNetCore/Extensions/PiranhaStartupExtensions.cs` | 22-59 | 38 | 1 |
| `PiranhaUrlExtensions` | `core/Piranha.AspNetCore/Extensions/PiranhaUrlExtensions.cs` | 21-335 | 315 | 6 |
| `IMediaHelper` | `core/Piranha.AspNetCore/Helpers/IMediaHelper.cs` | 20-48 | 29 | 1 |
| `IRequestHelper` | `core/Piranha.AspNetCore/Helpers/IRequestHelper.cs` | 17-38 | 22 | 0 |
| `ISiteHelper` | `core/Piranha.AspNetCore/Helpers/ISiteHelper.cs` | 20-64 | 45 | 1 |
| `MediaHelper` | `core/Piranha.AspNetCore/Helpers/MediaHelper.cs` | 20-92 | 73 | 2 |
| `RequestHelper` | `core/Piranha.AspNetCore/Helpers/RequestHelper.cs` | 17-38 | 22 | 0 |
| `SiteHelper` | `core/Piranha.AspNetCore/Helpers/SiteHelper.cs` | 20-81 | 62 | 2 |
| `PiranhaStartupFilter` | `core/Piranha.AspNetCore/Hosting/PiranhaStartupFilter.cs` | 21-40 | 20 | 1 |
| `MiddlewareBase` | `core/Piranha.AspNetCore/Http/MiddlewareBase.cs` | 20-112 | 93 | 5 |
| `RoutingMiddleware` | `core/Piranha.AspNetCore/Http/RoutingMiddleware.cs` | 25-552 | 528 | 4 |
| `SecurityMiddleware` | `core/Piranha.AspNetCore/Http/SecurityMiddleware.cs` | 22-57 | 36 | 2 |
| `SitemapMiddleware` | `core/Piranha.AspNetCore/Http/SitemapMiddleware.cs` | 24-142 | 119 | 3 |
| `ArchivePage` | `core/Piranha.AspNetCore/Models/ArchivePage.cs` | 37-103 | 67 | 2 |
| `SinglePage` | `core/Piranha.AspNetCore/Models/SinglePage.cs` | 21-71 | 51 | 2 |
| `SinglePageWithComments` | `core/Piranha.AspNetCore/Models/SinglePageWithComments.cs` | 22-104 | 83 | 3 |
| `SinglePost` | `core/Piranha.AspNetCore/Models/SinglePost.cs` | 21-71 | 51 | 2 |
| `SinglePostWithComments` | `core/Piranha.AspNetCore/Models/SinglePostWithComments.cs` | 22-104 | 83 | 3 |
| `SiteDescription` | `core/Piranha.AspNetCore/Models/SiteDescription.cs` | 18-34 | 17 | 0 |
| `RoutingOptions` | `core/Piranha.AspNetCore/RoutingOptions.cs` | 16-54 | 39 | 0 |
| `SecurityBuilder` | `core/Piranha.AspNetCore/Security/SecurityBuilder.cs` | 20-63 | 44 | 1 |
| `SecurityOptions` | `core/Piranha.AspNetCore/Security/SecurityOptions.cs` | 16-22 | 7 | 0 |
| `ApplicationService` | `core/Piranha.AspNetCore/Services/ApplicationService.cs` | 24-183 | 160 | 4 |
| `IApplicationService` | `core/Piranha.AspNetCore/Services/IApplicationService.cs` | 22-71 | 50 | 2 |
| `IModelLoader` | `core/Piranha.AspNetCore/Services/IModelLoader.cs` | 20-45 | 26 | 2 |
| `ModelLoader` | `core/Piranha.AspNetCore/Services/ModelLoader.cs` | 21-203 | 183 | 3 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `PiranhaHtmlExtensions.CssName` | `core/Piranha.AspNetCore/Extensions/PiranhaHtmlExtensions.cs` | 29-32 |
| `PiranhaHtmlExtensions.HtmlString` | `core/Piranha.AspNetCore/Extensions/PiranhaHtmlExtensions.cs` | 43-96 |
| `PiranhaHtmlExtensions.MetaTitle` | `core/Piranha.AspNetCore/Extensions/PiranhaHtmlExtensions.cs` | 98-101 |
| `PiranhaHtmlExtensions.MetaRobots` | `core/Piranha.AspNetCore/Extensions/PiranhaHtmlExtensions.cs` | 103-106 |
| `PiranhaHtmlExtensions.OgTitle` | `core/Piranha.AspNetCore/Extensions/PiranhaHtmlExtensions.cs` | 108-111 |
| `PiranhaHtmlExtensions.OgDescription` | `core/Piranha.AspNetCore/Extensions/PiranhaHtmlExtensions.cs` | 113-116 |
| `PiranhaHtmlExtensions.ClassNameToWebName` | `core/Piranha.AspNetCore/Extensions/PiranhaHtmlExtensions.cs` | 125-128 |
| `PiranhaSecurityExtensions.PiranhaServiceBuilder` | `core/Piranha.AspNetCore/Extensions/PiranhaSecurityExtensions.cs` | 33-47 |
| `PiranhaSecurityExtensions.IApplicationBuilder` | `core/Piranha.AspNetCore/Extensions/PiranhaSecurityExtensions.cs` | 54-57 |
| `PiranhaSecurityExtensions.ForUserAsync` | `core/Piranha.AspNetCore/Extensions/PiranhaSecurityExtensions.cs` | 68-98 |
| `PiranhaStartupExtensions.PiranhaServiceBuilder` | `core/Piranha.AspNetCore/Extensions/PiranhaStartupExtensions.cs` | 30-58 |
| `PiranhaUrlExtensions.Url` | `core/Piranha.AspNetCore/Extensions/PiranhaUrlExtensions.cs` | 232-235 |
| `PiranhaUrlExtensions.ContentUrl` | `core/Piranha.AspNetCore/Extensions/PiranhaUrlExtensions.cs` | 243-246 |
| `PiranhaUrlExtensions.AbsoluteUrl` | `core/Piranha.AspNetCore/Extensions/PiranhaUrlExtensions.cs` | 254-257 |
| `PiranhaUrlExtensions.AbsoluteContentUrl` | `core/Piranha.AspNetCore/Extensions/PiranhaUrlExtensions.cs` | 265-274 |
| `PiranhaUrlExtensions.AbsoluteUrlStart` | `core/Piranha.AspNetCore/Extensions/PiranhaUrlExtensions.cs` | 282-295 |
| `PiranhaUrlExtensions.GenerateUrl` | `core/Piranha.AspNetCore/Extensions/PiranhaUrlExtensions.cs` | 304-334 |
| `IMediaHelper.ResizeImage` | `core/Piranha.AspNetCore/Helpers/IMediaHelper.cs` | 47-47 |
| `ISiteHelper.GetContentAsync` | `core/Piranha.AspNetCore/Helpers/ISiteHelper.cs` | 63-63 |
| `MediaHelper.MediaHelper` | `core/Piranha.AspNetCore/Helpers/MediaHelper.cs` | 27-30 |
| `MediaHelper.ResizeImage` | `core/Piranha.AspNetCore/Helpers/MediaHelper.cs` | 67-91 |
| `SiteHelper.SiteHelper` | `core/Piranha.AspNetCore/Helpers/SiteHelper.cs` | 63-66 |
| `SiteHelper.GetContentAsync` | `core/Piranha.AspNetCore/Helpers/SiteHelper.cs` | 73-80 |
| `PiranhaStartupFilter.Configure` | `core/Piranha.AspNetCore/Hosting/PiranhaStartupFilter.cs` | 28-39 |
| `MiddlewareBase.MiddlewareBase` | `core/Piranha.AspNetCore/Http/MiddlewareBase.cs` | 46-52 |
| `MiddlewareBase.Task` | `core/Piranha.AspNetCore/Http/MiddlewareBase.cs` | 61-61 |
| `MiddlewareBase.IsHandled` | `core/Piranha.AspNetCore/Http/MiddlewareBase.cs` | 69-77 |
| `MiddlewareBase.IsDraft` | `core/Piranha.AspNetCore/Http/MiddlewareBase.cs` | 84-92 |
| `MiddlewareBase.IsManagerRequest` | `core/Piranha.AspNetCore/Http/MiddlewareBase.cs` | 99-111 |
| `RoutingMiddleware.RoutingMiddleware` | `core/Piranha.AspNetCore/Http/RoutingMiddleware.cs` | 35-38 |
| `RoutingMiddleware.Task` | `core/Piranha.AspNetCore/Http/RoutingMiddleware.cs` | 47-474 |
| `RoutingMiddleware.HandleCache` | `core/Piranha.AspNetCore/Http/RoutingMiddleware.cs` | 485-523 |
| `RoutingMiddleware.GetMatchingHost` | `core/Piranha.AspNetCore/Http/RoutingMiddleware.cs` | 531-551 |
| `SecurityMiddleware.SecurityMiddleware` | `core/Piranha.AspNetCore/Http/SecurityMiddleware.cs` | 32-36 |
| `SecurityMiddleware.Task` | `core/Piranha.AspNetCore/Http/SecurityMiddleware.cs` | 44-56 |
| `SitemapMiddleware.SitemapMiddleware` | `core/Piranha.AspNetCore/Http/SitemapMiddleware.cs` | 34-37 |
| `SitemapMiddleware.Task` | `core/Piranha.AspNetCore/Http/SitemapMiddleware.cs` | 46-96 |
| `SitemapMiddleware.GetPageUrlsAsync` | `core/Piranha.AspNetCore/Http/SitemapMiddleware.cs` | 98-141 |
| `ArchivePage.ArchivePage` | `core/Piranha.AspNetCore/Models/ArchivePage.cs` | 66-70 |
| `ArchivePage.OnGet` | `core/Piranha.AspNetCore/Models/ArchivePage.cs` | 82-102 |
| `SinglePage.SinglePage` | `core/Piranha.AspNetCore/Models/SinglePage.cs` | 43-47 |
| `SinglePage.OnGet` | `core/Piranha.AspNetCore/Models/SinglePage.cs` | 54-70 |
| `SinglePageWithComments.SinglePageWithComments` | `core/Piranha.AspNetCore/Models/SinglePageWithComments.cs` | 62-62 |
| `SinglePageWithComments.OnGet` | `core/Piranha.AspNetCore/Models/SinglePageWithComments.cs` | 69-78 |
| `SinglePageWithComments.OnPostSaveComment` | `core/Piranha.AspNetCore/Models/SinglePageWithComments.cs` | 85-103 |
| `SinglePost.SinglePost` | `core/Piranha.AspNetCore/Models/SinglePost.cs` | 43-47 |
| `SinglePost.OnGet` | `core/Piranha.AspNetCore/Models/SinglePost.cs` | 54-70 |
| `SinglePostWithComments.SinglePostWithComments` | `core/Piranha.AspNetCore/Models/SinglePostWithComments.cs` | 62-62 |
| `SinglePostWithComments.OnGet` | `core/Piranha.AspNetCore/Models/SinglePostWithComments.cs` | 69-78 |
| `SinglePostWithComments.OnPostSaveComment` | `core/Piranha.AspNetCore/Models/SinglePostWithComments.cs` | 85-103 |
| `SecurityBuilder.SecurityBuilder` | `core/Piranha.AspNetCore/Security/SecurityBuilder.cs` | 45-62 |
| `ApplicationService.ApplicationService` | `core/Piranha.AspNetCore/Services/ApplicationService.cs` | 75-81 |
| `ApplicationService.Task` | `core/Piranha.AspNetCore/Services/ApplicationService.cs` | 86-138 |
| `ApplicationService.GetGravatarUrl` | `core/Piranha.AspNetCore/Services/ApplicationService.cs` | 146-160 |
| `ApplicationService.GetFirstHost` | `core/Piranha.AspNetCore/Services/ApplicationService.cs` | 167-182 |
| `IApplicationService.Task` | `core/Piranha.AspNetCore/Services/IApplicationService.cs` | 62-62 |
| `IApplicationService.GetGravatarUrl` | `core/Piranha.AspNetCore/Services/IApplicationService.cs` | 70-70 |
| `IModelLoader.GetPageAsync` | `core/Piranha.AspNetCore/Services/IModelLoader.cs` | 32-32 |
| `IModelLoader.GetPostAsync` | `core/Piranha.AspNetCore/Services/IModelLoader.cs` | 44-44 |
| `ModelLoader.ModelLoader` | `core/Piranha.AspNetCore/Services/ModelLoader.cs` | 44-49 |
| `ModelLoader.GetPageAsync` | `core/Piranha.AspNetCore/Services/ModelLoader.cs` | 61-131 |
| `ModelLoader.GetPostAsync` | `core/Piranha.AspNetCore/Services/ModelLoader.cs` | 143-202 |

## `core/Piranha.AspNetCore.Hosting`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `PiranhaHostingExtensions` | `core/Piranha.AspNetCore.Hosting/Extensions/PiranhaHostingExtensions.cs` | 20-94 | 75 | 3 |
| `HttpCacheInfo` | `core/Piranha.AspNetCore.Hosting/Http/HttpCacheInfo.cs` | 16-27 | 12 | 0 |
| `HttpCaching` | `core/Piranha.AspNetCore.Hosting/Http/HttpCaching.cs` | 18-69 | 52 | 2 |
| `PiranhaApplication` | `core/Piranha.AspNetCore.Hosting/PiranhaApplication.cs` | 18-34 | 17 | 1 |
| `PiranhaApplicationBuilder` | `core/Piranha.AspNetCore.Hosting/PiranhaApplicationBuilder.cs` | 19-50 | 32 | 2 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `PiranhaHostingExtensions.WebApplicationBuilder` | `core/Piranha.AspNetCore.Hosting/Extensions/PiranhaHostingExtensions.cs` | 28-32 |
| `PiranhaHostingExtensions.IApplicationBuilder` | `core/Piranha.AspNetCore.Hosting/Extensions/PiranhaHostingExtensions.cs` | 41-61 |
| `PiranhaHostingExtensions.WebApplication` | `core/Piranha.AspNetCore.Hosting/Extensions/PiranhaHostingExtensions.cs` | 70-93 |
| `HttpCaching.IsCached` | `core/Piranha.AspNetCore.Hosting/Http/HttpCaching.cs` | 27-41 |
| `HttpCaching.HttpCacheInfo` | `core/Piranha.AspNetCore.Hosting/Http/HttpCaching.cs` | 48-68 |
| `PiranhaApplication.PiranhaApplication` | `core/Piranha.AspNetCore.Hosting/PiranhaApplication.cs` | 30-33 |
| `PiranhaApplicationBuilder.PiranhaApplicationBuilder` | `core/Piranha.AspNetCore.Hosting/PiranhaApplicationBuilder.cs` | 35-38 |
| `PiranhaApplicationBuilder.UseEndpoints` | `core/Piranha.AspNetCore.Hosting/PiranhaApplicationBuilder.cs` | 46-49 |

## `core/Piranha.AttributeBuilder`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `ContentTypeAttribute` | `core/Piranha.AttributeBuilder/ContentTypeAttribute.cs` | 16-35 | 20 | 1 |
| `ContentTypeBaseAttribute` | `core/Piranha.AttributeBuilder/ContentTypeBaseAttribute.cs` | 16-32 | 17 | 0 |
| `ContentTypeBuilder` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 22-727 | 706 | 15 |
| `ContentTypeBuilder.BuilderItem` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 24-28 | 5 | 0 |
| `ContentTypeEditorAttribute` | `core/Piranha.AttributeBuilder/ContentTypeEditorAttribute.cs` | 16-33 | 18 | 0 |
| `ContentTypeRouteAttribute` | `core/Piranha.AttributeBuilder/ContentTypeRouteAttribute.cs` | 16-28 | 13 | 0 |
| `PageTypeArchiveItemAttribute` | `core/Piranha.AttributeBuilder/PageTypeArchiveItemAttribute.cs` | 16-32 | 17 | 1 |
| `PageTypeAttribute` | `core/Piranha.AttributeBuilder/PageTypeAttribute.cs` | 16-50 | 35 | 1 |
| `PostTypeAttribute` | `core/Piranha.AttributeBuilder/PostTypeAttribute.cs` | 16-44 | 29 | 1 |
| `SiteTypeAttribute` | `core/Piranha.AttributeBuilder/SiteTypeAttribute.cs` | 16-23 | 8 | 1 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `ContentTypeAttribute.ContentTypeAttribute` | `core/Piranha.AttributeBuilder/ContentTypeAttribute.cs` | 34-34 |
| `ContentTypeBuilder.BuildAsync` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 145-206 |
| `ContentTypeBuilder.ContentTypeBuilder` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 213-216 |
| `ContentTypeBuilder.DeleteOrphansAsync` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 223-256 |
| `ContentTypeBuilder.Type` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 258-270 |
| `ContentTypeBuilder.ContentGroup` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 272-289 |
| `ContentTypeBuilder.ContentType` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 291-331 |
| `ContentTypeBuilder.PageType` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 333-407 |
| `ContentTypeBuilder.PostType` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 409-451 |
| `ContentTypeBuilder.SiteType` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 453-481 |
| `ContentTypeBuilder.GetRoutes` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 483-507 |
| `ContentTypeBuilder.GetEditors` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 509-541 |
| `ContentTypeBuilder.GetRegions` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 543-568 |
| `ContentTypeBuilder.GetRegionType` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 570-655 |
| `ContentTypeBuilder.GetFieldType` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 657-692 |
| `ContentTypeBuilder.RegisterField` | `core/Piranha.AttributeBuilder/ContentTypeBuilder.cs` | 694-726 |
| `PageTypeArchiveItemAttribute.PageTypeArchiveItemAttribute` | `core/Piranha.AttributeBuilder/PageTypeArchiveItemAttribute.cs` | 28-31 |
| `PageTypeAttribute.PageTypeAttribute` | `core/Piranha.AttributeBuilder/PageTypeAttribute.cs` | 46-49 |
| `PostTypeAttribute.PostTypeAttribute` | `core/Piranha.AttributeBuilder/PostTypeAttribute.cs` | 40-43 |
| `SiteTypeAttribute.SiteTypeAttribute` | `core/Piranha.AttributeBuilder/SiteTypeAttribute.cs` | 22-22 |

## `core/Piranha.Azure.BlobStorage`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `BlobStorage` | `core/Piranha.Azure.BlobStorage/BlobStorage.cs` | 18-174 | 157 | 8 |
| `BlobStorageModule` | `core/Piranha.Azure.BlobStorage/BlobStorageModule.cs` | 18-54 | 37 | 1 |
| `BlobStorageNaming` | `core/Piranha.Azure.BlobStorage/BlobStorageNaming.cs` | 17-21 | 5 | 0 |
| `BlobStorageExtensions` | `core/Piranha.Azure.BlobStorage/Extensions/BlobStorageExtensions.cs` | 16-113 | 98 | 2 |
| `BlobStorageSystemExtensions` | `core/Piranha.Azure.BlobStorage/Extensions/SystemExtensions.cs` | 13-19 | 7 | 1 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `BlobStorage.BlobStorage` | `core/Piranha.Azure.BlobStorage/BlobStorage.cs` | 58-65 |
| `BlobStorage.OpenAsync` | `core/Piranha.Azure.BlobStorage/BlobStorage.cs` | 67-70 |
| `BlobStorage.GetPublicUrl` | `core/Piranha.Azure.BlobStorage/BlobStorage.cs` | 78-82 |
| `BlobStorage.GetResourceName` | `core/Piranha.Azure.BlobStorage/BlobStorage.cs` | 102-107 |
| `BlobStorage.GetAsync` | `core/Piranha.Azure.BlobStorage/BlobStorage.cs` | 116-121 |
| `BlobStorage.PutAsync` | `core/Piranha.Azure.BlobStorage/BlobStorage.cs` | 150-153 |
| `BlobStorage.DeleteAsync` | `core/Piranha.Azure.BlobStorage/BlobStorage.cs` | 160-165 |
| `BlobStorage.Dispose` | `core/Piranha.Azure.BlobStorage/BlobStorage.cs` | 170-173 |
| `BlobStorageModule.Init` | `core/Piranha.Azure.BlobStorage/BlobStorageModule.cs` | 53-53 |
| `BlobStorageExtensions.PiranhaServiceBuilder` | `core/Piranha.Azure.BlobStorage/Extensions/BlobStorageExtensions.cs` | 51-61 |
| `BlobStorageExtensions.IServiceCollection` | `core/Piranha.Azure.BlobStorage/Extensions/BlobStorageExtensions.cs` | 99-112 |
| `BlobStorageSystemExtensions.IsSuccessStatusCode` | `core/Piranha.Azure.BlobStorage/Extensions/SystemExtensions.cs` | 15-18 |

## `core/Piranha.ImageSharp`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `ImageSharpExtensions` | `core/Piranha.ImageSharp/Extensions/ImageSharpExtensions.cs` | 15-38 | 24 | 2 |
| `ImageSharpProcessor` | `core/Piranha.ImageSharp/ImageSharpProcessor.cs` | 17-157 | 141 | 5 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `ImageSharpExtensions.PiranhaServiceBuilder` | `core/Piranha.ImageSharp/Extensions/ImageSharpExtensions.cs` | 17-23 |
| `ImageSharpExtensions.IServiceCollection` | `core/Piranha.ImageSharp/Extensions/ImageSharpExtensions.cs` | 31-37 |
| `ImageSharpProcessor.GetSize` | `core/Piranha.ImageSharp/ImageSharpProcessor.cs` | 40-45 |
| `ImageSharpProcessor.Crop` | `core/Piranha.ImageSharp/ImageSharpProcessor.cs` | 56-70 |
| `ImageSharpProcessor.Scale` | `core/Piranha.ImageSharp/ImageSharpProcessor.cs` | 80-94 |
| `ImageSharpProcessor.CropScale` | `core/Piranha.ImageSharp/ImageSharpProcessor.cs` | 105-140 |
| `ImageSharpProcessor.AutoOrient` | `core/Piranha.ImageSharp/ImageSharpProcessor.cs` | 147-156 |

## `core/Piranha.Local.FileStorage`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `FileStorageExtensions` | `core/Piranha.Local.FileStorage/Extensions/FileStorageExtensions.cs` | 15-41 | 27 | 1 |
| `FileStorageStartupExtensions` | `core/Piranha.Local.FileStorage/Extensions/FileStorageStartupExtensions.cs` | 15-39 | 25 | 1 |
| `FileStorage` | `core/Piranha.Local.FileStorage/FileStorage.cs` | 15-130 | 116 | 4 |
| `FileStorageModule` | `core/Piranha.Local.FileStorage/FileStorageModule.cs` | 18-54 | 37 | 1 |
| `FileStorageNaming` | `core/Piranha.Local.FileStorage/FileStorageNaming.cs` | 17-21 | 5 | 0 |
| `FileStorageSession` | `core/Piranha.Local.FileStorage/FileStorageSession.cs` | 15-156 | 142 | 6 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `FileStorageExtensions.IServiceCollection` | `core/Piranha.Local.FileStorage/Extensions/FileStorageExtensions.cs` | 27-40 |
| `FileStorageStartupExtensions.PiranhaServiceBuilder` | `core/Piranha.Local.FileStorage/Extensions/FileStorageStartupExtensions.cs` | 27-38 |
| `FileStorage.FileStorage` | `core/Piranha.Local.FileStorage/FileStorage.cs` | 29-51 |
| `FileStorage.OpenAsync` | `core/Piranha.Local.FileStorage/FileStorage.cs` | 57-63 |
| `FileStorage.GetPublicUrl` | `core/Piranha.Local.FileStorage/FileStorage.cs` | 71-92 |
| `FileStorage.GetResourceName` | `core/Piranha.Local.FileStorage/FileStorage.cs` | 112-129 |
| `FileStorageModule.Init` | `core/Piranha.Local.FileStorage/FileStorageModule.cs` | 53-53 |
| `FileStorageSession.FileStorageSession` | `core/Piranha.Local.FileStorage/FileStorageSession.cs` | 29-35 |
| `FileStorageSession.GetAsync` | `core/Piranha.Local.FileStorage/FileStorageSession.cs` | 44-57 |
| `FileStorageSession.PutAsync` | `core/Piranha.Local.FileStorage/FileStorageSession.cs` | 88-99 |
| `FileStorageSession.DeleteAsync` | `core/Piranha.Local.FileStorage/FileStorageSession.cs` | 106-131 |
| `FileStorageSession.Dispose` | `core/Piranha.Local.FileStorage/FileStorageSession.cs` | 136-139 |
| `FileStorageSession.EnsureFolder` | `core/Piranha.Local.FileStorage/FileStorageSession.cs` | 146-155 |

## `core/Piranha.Manager`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `Actions` | `core/Piranha.Manager/Actions.cs` | 18-198 | 181 | 0 |
| `Actions.ModalActions` | `core/Piranha.Manager/Actions.cs` | 20-31 | 12 | 1 |
| `Actions.ToolbarActions` | `core/Piranha.Manager/Actions.cs` | 33-187 | 155 | 1 |
| `AliasEditViewModel` | `core/Piranha.Manager/Areas/Manager/Pages/AliasEdit.cshtml.cs` | 16-19 | 4 | 0 |
| `CommentListViewModel` | `core/Piranha.Manager/Areas/Manager/Pages/CommentList.cshtml.cs` | 16-19 | 4 | 0 |
| `ConfigEditViewModel` | `core/Piranha.Manager/Areas/Manager/Pages/ConfigEdit.cshtml.cs` | 16-19 | 4 | 0 |
| `ContentEditViewModel` | `core/Piranha.Manager/Areas/Manager/Pages/ContentEdit.cshtml.cs` | 16-19 | 4 | 0 |
| `ContentListViewModel` | `core/Piranha.Manager/Areas/Manager/Pages/ContentList.cshtml.cs` | 16-19 | 4 | 0 |
| `IndexModel` | `core/Piranha.Manager/Areas/Manager/Pages/Index.cshtml.cs` | 18-37 | 20 | 2 |
| `MediaListViewModel` | `core/Piranha.Manager/Areas/Manager/Pages/MediaList.cshtml.cs` | 16-19 | 4 | 0 |
| `ModuleListViewModel` | `core/Piranha.Manager/Areas/Manager/Pages/ModuleList.cshtml.cs` | 16-19 | 4 | 0 |
| `PageEditViewModel` | `core/Piranha.Manager/Areas/Manager/Pages/PageEdit.cshtml.cs` | 16-19 | 4 | 0 |
| `PageListViewModel` | `core/Piranha.Manager/Areas/Manager/Pages/PageList.cshtml.cs` | 16-19 | 4 | 0 |
| `PagePreviewModel` | `core/Piranha.Manager/Areas/Manager/Pages/PagePreview.cshtml.cs` | 19-45 | 27 | 2 |
| `PostEditViewModel` | `core/Piranha.Manager/Areas/Manager/Pages/PostEdit.cshtml.cs` | 16-19 | 4 | 0 |
| `PostPreviewModel` | `core/Piranha.Manager/Areas/Manager/Pages/PostPreview.cshtml.cs` | 19-45 | 27 | 2 |
| `AliasApiController` | `core/Piranha.Manager/Controllers/AliasApiController.cs` | 22-118 | 97 | 4 |
| `AuthController` | `core/Piranha.Manager/Controllers/AuthController.cs` | 19-55 | 37 | 2 |
| `CommentApiController` | `core/Piranha.Manager/Controllers/CommentApiController.cs` | 21-106 | 86 | 5 |
| `CommentApiController.ApprovalModel` | `core/Piranha.Manager/Controllers/CommentApiController.cs` | 28-32 | 5 | 0 |
| `ConfigApiController` | `core/Piranha.Manager/Controllers/ConfigApiController.cs` | 21-83 | 63 | 3 |
| `ContentApiController` | `core/Piranha.Manager/Controllers/ContentApiController.cs` | 22-263 | 242 | 10 |
| `LanguageApiController` | `core/Piranha.Manager/Controllers/LanguageApiController.cs` | 21-114 | 94 | 4 |
| `ManagerController` | `core/Piranha.Manager/Controllers/ManagerController.cs` | 19-89 | 71 | 4 |
| `MediaApiController` | `core/Piranha.Manager/Controllers/MediaApiController.cs` | 23-326 | 304 | 10 |
| `ModuleApiController` | `core/Piranha.Manager/Controllers/ModuleApiController.cs` | 21-49 | 29 | 2 |
| `PageApiController` | `core/Piranha.Manager/Controllers/PageApiController.cs` | 23-380 | 358 | 16 |
| `PermissionApiController` | `core/Piranha.Manager/Controllers/PermissionApiController.cs` | 20-82 | 63 | 2 |
| `PostApiController` | `core/Piranha.Manager/Controllers/PostApiController.cs` | 23-272 | 250 | 11 |
| `SiteApiController` | `core/Piranha.Manager/Controllers/SiteApiController.cs` | 22-201 | 180 | 7 |
| `EditorConfig` | `core/Piranha.Manager/Editor/EditorConfig.cs` | 18-71 | 54 | 1 |
| `EditorScripts` | `core/Piranha.Manager/Editor/EditorScripts.cs` | 16-20 | 5 | 0 |
| `EditorStyle` | `core/Piranha.Manager/Editor/EditorStyle.cs` | 16-39 | 24 | 0 |
| `EditorStyleType` | `core/Piranha.Manager/Editor/EditorStyleType.cs` | 16-21 | 6 | 0 |
| `ActionList` | `core/Piranha.Manager/Extend/ActionList.cs` | 13-28 | 16 | 1 |
| `IAction` | `core/Piranha.Manager/Extend/IAction.cs` | 13-19 | 7 | 0 |
| `ModalAction` | `core/Piranha.Manager/Extend/ModalAction.cs` | 13-74 | 62 | 0 |
| `ToolbarAction` | `core/Piranha.Manager/Extend/ToolbarAction.cs` | 13-31 | 19 | 0 |
| `ManagerModuleExtensions` | `core/Piranha.Manager/Extensions/ManagerExtensions.cs` | 22-180 | 159 | 5 |
| `ManagerStartupExtensions` | `core/Piranha.Manager/Extensions/ManagerStartupExtensions.cs` | 18-79 | 62 | 2 |
| `RoutedContentExtensions` | `core/Piranha.Manager/Extensions/RoutedContentExtensions.cs` | 16-32 | 17 | 1 |
| `PreviewHub` | `core/Piranha.Manager/Hubs/PreviewHub.cs` | 18-21 | 4 | 0 |
| `ManagerOptions` | `core/Piranha.Manager/ManagerOptions.cs` | 15-34 | 20 | 0 |
| `ECrossOriginPolicy` | `core/Piranha.Manager/ManagerScriptDefinition.cs` | 13-18 | 6 | 0 |
| `ManagerScriptDefinition` | `core/Piranha.Manager/ManagerScriptDefinition.cs` | 23-140 | 118 | 5 |
| `Menu` | `core/Piranha.Manager/Menu.cs` | 16-96 | 81 | 0 |
| `MenuExtensions` | `core/Piranha.Manager/MenuExtensions.cs` | 16-65 | 50 | 1 |
| `MenuItem` | `core/Piranha.Manager/MenuItem.cs` | 16-52 | 37 | 0 |
| `MenuItemList` | `core/Piranha.Manager/MenuItemList.cs` | 13-24 | 12 | 0 |
| `AliasListModel` | `core/Piranha.Manager/Models/AliasListModel.cs` | 16-79 | 64 | 0 |
| `AliasListModel.AliasItem` | `core/Piranha.Manager/Models/AliasListModel.cs` | 21-47 | 27 | 0 |
| `AliasListModel.AliasSite` | `core/Piranha.Manager/Models/AliasListModel.cs` | 49-53 | 5 | 0 |
| `AsyncResult` | `core/Piranha.Manager/Models/AsyncResult.cs` | 24-30 | 7 | 0 |
| `BlockListModel` | `core/Piranha.Manager/Models/BlockListModel.cs` | 16-64 | 49 | 0 |
| `BlockListModel.ListCategory` | `core/Piranha.Manager/Models/BlockListModel.cs` | 21-32 | 12 | 0 |
| `BlockListModel.BlockItem` | `core/Piranha.Manager/Models/BlockListModel.cs` | 37-53 | 17 | 0 |
| `CommentListModel` | `core/Piranha.Manager/Models/CommentListModel.cs` | 13-43 | 31 | 0 |
| `CommentListModel.CommentItem` | `core/Piranha.Manager/Models/CommentListModel.cs` | 15-27 | 13 | 0 |
| `ConfigModel` | `core/Piranha.Manager/Models/ConfigModel.cs` | 16-34 | 19 | 0 |
| `BlockGenericModel` | `core/Piranha.Manager/Models/Content/BlockGenericModel.cs` | 16-38 | 23 | 0 |
| `BlockGroupModel` | `core/Piranha.Manager/Models/Content/BlockGroupModel.cs` | 16-37 | 22 | 0 |
| `BlockItemModel` | `core/Piranha.Manager/Models/Content/BlockItemModel.cs` | 18-31 | 14 | 0 |
| `BlockMeta` | `core/Piranha.Manager/Models/Content/BlockMeta.cs` | 16-42 | 27 | 0 |
| `BlockModel` | `core/Piranha.Manager/Models/Content/BlockModel.cs` | 16-22 | 7 | 0 |
| `ContentEditModel` | `core/Piranha.Manager/Models/Content/ContentEditModel.cs` | 16-57 | 42 | 0 |
| `ContentMeta` | `core/Piranha.Manager/Models/Content/ContentMeta.cs` | 16-52 | 37 | 0 |
| `ContentTypeModel` | `core/Piranha.Manager/Models/Content/ContentTypeModel.cs` | 13-34 | 22 | 0 |
| `EditorModel` | `core/Piranha.Manager/Models/Content/EditorModel.cs` | 16-37 | 22 | 0 |
| `FieldMeta` | `core/Piranha.Manager/Models/Content/FieldMeta.cs` | 16-47 | 32 | 0 |
| `FieldModel` | `core/Piranha.Manager/Models/Content/FieldModel.cs` | 18-29 | 12 | 0 |
| `RegionItemModel` | `core/Piranha.Manager/Models/Content/RegionItemModel.cs` | 16-37 | 22 | 0 |
| `RegionMeta` | `core/Piranha.Manager/Models/Content/RegionMeta.cs` | 16-42 | 27 | 0 |
| `RegionModel` | `core/Piranha.Manager/Models/Content/RegionModel.cs` | 16-28 | 13 | 0 |
| `ContentEditModel` | `core/Piranha.Manager/Models/ContentEditModel.cs` | 16-146 | 131 | 0 |
| `ContentListModel` | `core/Piranha.Manager/Models/ContentListModel.cs` | 19-36 | 18 | 0 |
| `ContentListModel.ContentItem` | `core/Piranha.Manager/Models/ContentListModel.cs` | 21-29 | 9 | 0 |
| `ContentState` | `core/Piranha.Manager/Models/ContentState.cs` | 16-22 | 7 | 0 |
| `LanguageEditModel` | `core/Piranha.Manager/Models/LanguageEditModel.cs` | 18-29 | 12 | 0 |
| `MediaFolderModel` | `core/Piranha.Manager/Models/MediaFolderModel.cs` | 13-18 | 6 | 0 |
| `MediaListModel` | `core/Piranha.Manager/Models/MediaListModel.cs` | 18-184 | 167 | 0 |
| `MediaListModel.FolderItem` | `core/Piranha.Manager/Models/MediaListModel.cs` | 26-42 | 17 | 0 |
| `MediaListModel.MediaItem` | `core/Piranha.Manager/Models/MediaListModel.cs` | 47-123 | 77 | 0 |
| `MediaUploadModel` | `core/Piranha.Manager/Models/MediaUploadModel.cs` | 18-35 | 18 | 0 |
| `ModuleListModel` | `core/Piranha.Manager/Models/ModuleListModel.cs` | 16-35 | 20 | 0 |
| `ModuleListModel.ModuleItem` | `core/Piranha.Manager/Models/ModuleListModel.cs` | 21-29 | 9 | 0 |
| `PageEditModel` | `core/Piranha.Manager/Models/PageEditModel.cs` | 18-201 | 184 | 0 |
| `PageListModel` | `core/Piranha.Manager/Models/PageListModel.cs` | 18-54 | 37 | 0 |
| `PageListModel.PageSite` | `core/Piranha.Manager/Models/PageListModel.cs` | 20-27 | 8 | 0 |
| `PageListModel.PageItem` | `core/Piranha.Manager/Models/PageListModel.cs` | 29-49 | 21 | 0 |
| `PermissionModel` | `core/Piranha.Manager/Models/PermissionModel.cs` | 13-70 | 58 | 0 |
| `PermissionModel.AliasPermissions` | `core/Piranha.Manager/Models/PermissionModel.cs` | 15-19 | 5 | 0 |
| `PermissionModel.CommentPermissions` | `core/Piranha.Manager/Models/PermissionModel.cs` | 21-25 | 5 | 0 |
| `PermissionModel.MediaPermissions` | `core/Piranha.Manager/Models/PermissionModel.cs` | 27-34 | 8 | 0 |
| `PermissionModel.PagePermissions` | `core/Piranha.Manager/Models/PermissionModel.cs` | 36-44 | 9 | 0 |
| `PermissionModel.PostPermissions` | `core/Piranha.Manager/Models/PermissionModel.cs` | 46-54 | 9 | 0 |
| `PermissionModel.SitePermissions` | `core/Piranha.Manager/Models/PermissionModel.cs` | 56-62 | 7 | 0 |
| `PostEditModel` | `core/Piranha.Manager/Models/PostEditModel.cs` | 18-184 | 167 | 0 |
| `PostListModel` | `core/Piranha.Manager/Models/PostListModel.cs` | 13-49 | 37 | 0 |
| `PostListModel.PostItem` | `core/Piranha.Manager/Models/PostListModel.cs` | 15-28 | 14 | 0 |
| `PostListModel.PostTypeItem` | `core/Piranha.Manager/Models/PostListModel.cs` | 30-35 | 6 | 0 |
| `PostListModel.CategoryItem` | `core/Piranha.Manager/Models/PostListModel.cs` | 37-41 | 5 | 0 |
| `PostModalModel` | `core/Piranha.Manager/Models/PostModalModel.cs` | 13-46 | 34 | 0 |
| `PostModalModel.PostModalItem` | `core/Piranha.Manager/Models/PostModalModel.cs` | 15-21 | 7 | 0 |
| `PostModalModel.SiteItem` | `core/Piranha.Manager/Models/PostModalModel.cs` | 23-27 | 5 | 0 |
| `PostModalModel.ArchiveItem` | `core/Piranha.Manager/Models/PostModalModel.cs` | 29-34 | 6 | 0 |
| `RouteModel` | `core/Piranha.Manager/Models/RouteModel.cs` | 13-17 | 5 | 0 |
| `SiteContentEditModel` | `core/Piranha.Manager/Models/SiteContentEditModel.cs` | 16-16 | 1 | 0 |
| `SiteEditModel` | `core/Piranha.Manager/Models/SiteEditModel.cs` | 20-74 | 55 | 1 |
| `SiteListModel` | `core/Piranha.Manager/Models/SiteListModel.cs` | 16-37 | 22 | 0 |
| `StatusMessage` | `core/Piranha.Manager/Models/StatusMessage.cs` | 16-39 | 24 | 0 |
| `StructureModel` | `core/Piranha.Manager/Models/StructureModel.cs` | 13-45 | 33 | 0 |
| `StructureModel.StructureItem` | `core/Piranha.Manager/Models/StructureModel.cs` | 15-34 | 20 | 1 |
| `Module` | `core/Piranha.Manager/Module.cs` | 17-176 | 160 | 2 |
| `PermissionsStructure` | `core/Piranha.Manager/PermissionStructure.cs` | 13-28 | 16 | 1 |
| `Permission` | `core/Piranha.Manager/Permissions.cs` | 16-123 | 108 | 1 |
| `PreviewSize` | `core/Piranha.Manager/PreviewSize.cs` | 13-29 | 17 | 0 |
| `AliasService` | `core/Piranha.Manager/Services/AliasService.cs` | 16-119 | 104 | 4 |
| `CommentService` | `core/Piranha.Manager/Services/CommentService.cs` | 16-153 | 138 | 3 |
| `ConfigService` | `core/Piranha.Manager/Services/ConfigService.cs` | 15-84 | 70 | 3 |
| `ContentService` | `core/Piranha.Manager/Services/ContentService.cs` | 22-570 | 549 | 6 |
| `ContentTypeService` | `core/Piranha.Manager/Services/ContentTypeService.cs` | 20-389 | 370 | 9 |
| `ContentUtils` | `core/Piranha.Manager/Services/ContentUtils.cs` | 19-90 | 72 | 2 |
| `LanguageService` | `core/Piranha.Manager/Services/LanguageService.cs` | 16-113 | 98 | 4 |
| `MediaService` | `core/Piranha.Manager/Services/MediaService.cs` | 17-301 | 285 | 10 |
| `ModuleService` | `core/Piranha.Manager/Services/ModuleService.cs` | 15-39 | 25 | 1 |
| `PageService` | `core/Piranha.Manager/Services/PageService.cs` | 24-886 | 863 | 19 |
| `PostService` | `core/Piranha.Manager/Services/PostService.cs` | 24-703 | 680 | 7 |
| `SiteService` | `core/Piranha.Manager/Services/SiteService.cs` | 23-332 | 310 | 7 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `ModalActions.ModalActions` | `core/Piranha.Manager/Actions.cs` | 30-30 |
| `ToolbarActions.ToolbarActions` | `core/Piranha.Manager/Actions.cs` | 186-186 |
| `IndexModel.IndexModel` | `core/Piranha.Manager/Areas/Manager/Pages/Index.cshtml.cs` | 23-26 |
| `IndexModel.OnGet` | `core/Piranha.Manager/Areas/Manager/Pages/Index.cshtml.cs` | 27-36 |
| `PagePreviewModel.PagePreviewModel` | `core/Piranha.Manager/Areas/Manager/Pages/PagePreview.cshtml.cs` | 26-29 |
| `PagePreviewModel.OnGet` | `core/Piranha.Manager/Areas/Manager/Pages/PagePreview.cshtml.cs` | 31-44 |
| `PostPreviewModel.PostPreviewModel` | `core/Piranha.Manager/Areas/Manager/Pages/PostPreview.cshtml.cs` | 26-29 |
| `PostPreviewModel.OnGet` | `core/Piranha.Manager/Areas/Manager/Pages/PostPreview.cshtml.cs` | 31-44 |
| `AliasApiController.AliasApiController` | `core/Piranha.Manager/Controllers/AliasApiController.cs` | 36-41 |
| `AliasApiController.List` | `core/Piranha.Manager/Controllers/AliasApiController.cs` | 47-53 |
| `AliasApiController.Save` | `core/Piranha.Manager/Controllers/AliasApiController.cs` | 60-89 |
| `AliasApiController.Delete` | `core/Piranha.Manager/Controllers/AliasApiController.cs` | 97-117 |
| `AuthController.AuthController` | `core/Piranha.Manager/Controllers/AuthController.cs` | 33-37 |
| `AuthController.IActionResult` | `core/Piranha.Manager/Controllers/AuthController.cs` | 39-54 |
| `CommentApiController.CommentApiController` | `core/Piranha.Manager/Controllers/CommentApiController.cs` | 40-44 |
| `CommentApiController.List` | `core/Piranha.Manager/Controllers/CommentApiController.cs` | 50-56 |
| `CommentApiController.Approve` | `core/Piranha.Manager/Controllers/CommentApiController.cs` | 58-73 |
| `CommentApiController.UnApprove` | `core/Piranha.Manager/Controllers/CommentApiController.cs` | 75-90 |
| `CommentApiController.Delete` | `core/Piranha.Manager/Controllers/CommentApiController.cs` | 92-105 |
| `ConfigApiController.ConfigApiController` | `core/Piranha.Manager/Controllers/ConfigApiController.cs` | 33-36 |
| `ConfigApiController.ConfigModel` | `core/Piranha.Manager/Controllers/ConfigApiController.cs` | 42-48 |
| `ConfigApiController.AsyncResult` | `core/Piranha.Manager/Controllers/ConfigApiController.cs` | 54-82 |
| `ContentApiController.ContentApiController` | `core/Piranha.Manager/Controllers/ContentApiController.cs` | 36-41 |
| `ContentApiController.BlockListModel` | `core/Piranha.Manager/Controllers/ContentApiController.cs` | 76-81 |
| `ContentApiController.CreateBlockAsync` | `core/Piranha.Manager/Controllers/ContentApiController.cs` | 88-99 |
| `ContentApiController.CreateRegionAsync` | `core/Piranha.Manager/Controllers/ContentApiController.cs` | 108-129 |
| `ContentApiController.List` | `core/Piranha.Manager/Controllers/ContentApiController.cs` | 139-147 |
| `ContentApiController.Get` | `core/Piranha.Manager/Controllers/ContentApiController.cs` | 155-161 |
| `ContentApiController.GetInfo` | `core/Piranha.Manager/Controllers/ContentApiController.cs` | 169-175 |
| `ContentApiController.Create` | `core/Piranha.Manager/Controllers/ContentApiController.cs` | 182-188 |
| `ContentApiController.Save` | `core/Piranha.Manager/Controllers/ContentApiController.cs` | 195-223 |
| `ContentApiController.Delete` | `core/Piranha.Manager/Controllers/ContentApiController.cs` | 230-262 |
| `LanguageApiController.LanguageApiController` | `core/Piranha.Manager/Controllers/LanguageApiController.cs` | 34-38 |
| `LanguageApiController.Get` | `core/Piranha.Manager/Controllers/LanguageApiController.cs` | 44-49 |
| `LanguageApiController.Save` | `core/Piranha.Manager/Controllers/LanguageApiController.cs` | 55-81 |
| `LanguageApiController.Delete` | `core/Piranha.Manager/Controllers/LanguageApiController.cs` | 87-113 |
| `ManagerController.OnActionExecuting` | `core/Piranha.Manager/Controllers/ManagerController.cs` | 22-34 |
| `ManagerController.SuccessMessage` | `core/Piranha.Manager/Controllers/ManagerController.cs` | 41-52 |
| `ManagerController.ErrorMessage` | `core/Piranha.Manager/Controllers/ManagerController.cs` | 59-70 |
| `ManagerController.InformationMessage` | `core/Piranha.Manager/Controllers/ManagerController.cs` | 77-88 |
| `MediaApiController.MediaApiController` | `core/Piranha.Manager/Controllers/MediaApiController.cs` | 34-39 |
| `MediaApiController.Get` | `core/Piranha.Manager/Controllers/MediaApiController.cs` | 45-56 |
| `MediaApiController.GetUrl` | `core/Piranha.Manager/Controllers/MediaApiController.cs` | 65-83 |
| `MediaApiController.List` | `core/Piranha.Manager/Controllers/MediaApiController.cs` | 89-94 |
| `MediaApiController.SaveMeta` | `core/Piranha.Manager/Controllers/MediaApiController.cs` | 100-120 |
| `MediaApiController.SaveFolder` | `core/Piranha.Manager/Controllers/MediaApiController.cs` | 122-151 |
| `MediaApiController.DeleteFolder` | `core/Piranha.Manager/Controllers/MediaApiController.cs` | 153-182 |
| `MediaApiController.Upload` | `core/Piranha.Manager/Controllers/MediaApiController.cs` | 188-237 |
| `MediaApiController.Move` | `core/Piranha.Manager/Controllers/MediaApiController.cs` | 239-296 |
| `MediaApiController.Delete` | `core/Piranha.Manager/Controllers/MediaApiController.cs` | 298-325 |
| `ModuleApiController.ModuleApiController` | `core/Piranha.Manager/Controllers/ModuleApiController.cs` | 33-36 |
| `ModuleApiController.ModuleListModel` | `core/Piranha.Manager/Controllers/ModuleApiController.cs` | 42-48 |
| `PageApiController.PageApiController` | `core/Piranha.Manager/Controllers/PageApiController.cs` | 39-46 |
| `PageApiController.List` | `core/Piranha.Manager/Controllers/PageApiController.cs` | 52-60 |
| `PageApiController.Sitemap` | `core/Piranha.Manager/Controllers/PageApiController.cs` | 66-75 |
| `PageApiController.Archives` | `core/Piranha.Manager/Controllers/PageApiController.cs` | 81-90 |
| `PageApiController.Get` | `core/Piranha.Manager/Controllers/PageApiController.cs` | 97-103 |
| `PageApiController.GetInfo` | `core/Piranha.Manager/Controllers/PageApiController.cs` | 111-117 |
| `PageApiController.Create` | `core/Piranha.Manager/Controllers/PageApiController.cs` | 125-131 |
| `PageApiController.CreateRelative` | `core/Piranha.Manager/Controllers/PageApiController.cs` | 140-146 |
| `PageApiController.CopyRelative` | `core/Piranha.Manager/Controllers/PageApiController.cs` | 169-175 |
| `PageApiController.Detach` | `core/Piranha.Manager/Controllers/PageApiController.cs` | 182-199 |
| `PageApiController.SaveDraft` | `core/Piranha.Manager/Controllers/PageApiController.cs` | 228-237 |
| `PageApiController.SaveUnpublish` | `core/Piranha.Manager/Controllers/PageApiController.cs` | 244-256 |
| `PageApiController.Revert` | `core/Piranha.Manager/Controllers/PageApiController.cs` | 258-281 |
| `PageApiController.Delete` | `core/Piranha.Manager/Controllers/PageApiController.cs` | 288-320 |
| `PageApiController.Move` | `core/Piranha.Manager/Controllers/PageApiController.cs` | 322-345 |
| `PageApiController.Save` | `core/Piranha.Manager/Controllers/PageApiController.cs` | 353-379 |
| `PermissionApiController.PermissionApiController` | `core/Piranha.Manager/Controllers/PermissionApiController.cs` | 32-35 |
| `PermissionApiController.Get` | `core/Piranha.Manager/Controllers/PermissionApiController.cs` | 37-81 |
| `PostApiController.PostApiController` | `core/Piranha.Manager/Controllers/PostApiController.cs` | 38-44 |
| `PostApiController.List` | `core/Piranha.Manager/Controllers/PostApiController.cs` | 50-56 |
| `PostApiController.Get` | `core/Piranha.Manager/Controllers/PostApiController.cs` | 63-69 |
| `PostApiController.GetInfo` | `core/Piranha.Manager/Controllers/PostApiController.cs` | 77-83 |
| `PostApiController.Create` | `core/Piranha.Manager/Controllers/PostApiController.cs` | 91-97 |
| `PostApiController.Modal` | `core/Piranha.Manager/Controllers/PostApiController.cs` | 99-105 |
| `PostApiController.SaveDraft` | `core/Piranha.Manager/Controllers/PostApiController.cs` | 134-143 |
| `PostApiController.SaveUnpublish` | `core/Piranha.Manager/Controllers/PostApiController.cs` | 150-162 |
| `PostApiController.Revert` | `core/Piranha.Manager/Controllers/PostApiController.cs` | 164-187 |
| `PostApiController.Delete` | `core/Piranha.Manager/Controllers/PostApiController.cs` | 195-227 |
| `PostApiController.Save` | `core/Piranha.Manager/Controllers/PostApiController.cs` | 235-271 |
| `SiteApiController.SiteApiController` | `core/Piranha.Manager/Controllers/SiteApiController.cs` | 35-39 |
| `SiteApiController.Get` | `core/Piranha.Manager/Controllers/SiteApiController.cs` | 46-52 |
| `SiteApiController.GetContent` | `core/Piranha.Manager/Controllers/SiteApiController.cs` | 59-71 |
| `SiteApiController.Create` | `core/Piranha.Manager/Controllers/SiteApiController.cs` | 77-83 |
| `SiteApiController.Save` | `core/Piranha.Manager/Controllers/SiteApiController.cs` | 90-122 |
| `SiteApiController.SaveContent` | `core/Piranha.Manager/Controllers/SiteApiController.cs` | 129-161 |
| `SiteApiController.Delete` | `core/Piranha.Manager/Controllers/SiteApiController.cs` | 168-200 |
| `EditorConfig.FromFile` | `core/Piranha.Manager/Editor/EditorConfig.cs` | 59-70 |
| `ActionList.Remove` | `core/Piranha.Manager/Extend/ActionList.cs` | 19-27 |
| `ManagerModuleExtensions.IServiceCollection` | `core/Piranha.Manager/Extensions/ManagerExtensions.cs` | 40-122 |
| `ManagerModuleExtensions.IApplicationBuilder` | `core/Piranha.Manager/Extensions/ManagerExtensions.cs` | 129-137 |
| `ManagerModuleExtensions.MapPiranhaManager` | `core/Piranha.Manager/Extensions/ManagerExtensions.cs` | 144-148 |
| `ManagerModuleExtensions.IMvcBuilder` | `core/Piranha.Manager/Extensions/ManagerExtensions.cs` | 150-168 |
| `ManagerModuleExtensions.Manager` | `core/Piranha.Manager/Extensions/ManagerExtensions.cs` | 176-179 |
| `ManagerStartupExtensions.PiranhaServiceBuilder` | `core/Piranha.Manager/Extensions/ManagerStartupExtensions.cs` | 27-58 |
| `ManagerStartupExtensions.PiranhaApplicationBuilder` | `core/Piranha.Manager/Extensions/ManagerStartupExtensions.cs` | 65-78 |
| `RoutedContentExtensions.GetState` | `core/Piranha.Manager/Extensions/RoutedContentExtensions.cs` | 18-31 |
| `ManagerScriptDefinition.GetCrossOriginValueStrValue` | `core/Piranha.Manager/ManagerScriptDefinition.cs` | 42-55 |
| `ManagerScriptDefinition.GetHashCode` | `core/Piranha.Manager/ManagerScriptDefinition.cs` | 67-73 |
| `ManagerScriptDefinition.ManagerScriptDefinition` | `core/Piranha.Manager/ManagerScriptDefinition.cs` | 75-91 |
| `ManagerScriptDefinition.ToString` | `core/Piranha.Manager/ManagerScriptDefinition.cs` | 98-98 |
| `ManagerScriptDefinition.Equals` | `core/Piranha.Manager/ManagerScriptDefinition.cs` | 126-139 |
| `MenuExtensions.GetForUser` | `core/Piranha.Manager/MenuExtensions.cs` | 25-64 |
| `SiteEditModel.SiteEditModel` | `core/Piranha.Manager/Models/SiteEditModel.cs` | 70-73 |
| `StructureItem.StructureItem` | `core/Piranha.Manager/Models/StructureModel.cs` | 30-33 |
| `Module.Module` | `core/Piranha.Manager/Module.cs` | 154-159 |
| `Module.Init` | `core/Piranha.Manager/Module.cs` | 164-175 |
| `PermissionsStructure.PermissionsStructure` | `core/Piranha.Manager/PermissionStructure.cs` | 21-24 |
| `Permission.All` | `core/Piranha.Manager/Permissions.cs` | 77-122 |
| `AliasService.AliasService` | `core/Piranha.Manager/Services/AliasService.cs` | 24-27 |
| `AliasService.GetList` | `core/Piranha.Manager/Services/AliasService.cs` | 35-77 |
| `AliasService.Task` | `core/Piranha.Manager/Services/AliasService.cs` | 83-93 |
| `AliasService.Delete` | `core/Piranha.Manager/Services/AliasService.cs` | 100-118 |
| `CommentService.CommentService` | `core/Piranha.Manager/Services/CommentService.cs` | 24-27 |
| `CommentService.Get` | `core/Piranha.Manager/Services/CommentService.cs` | 34-87 |
| `CommentService.Task` | `core/Piranha.Manager/Services/CommentService.cs` | 135-152 |
| `ConfigService.ConfigService` | `core/Piranha.Manager/Services/ConfigService.cs` | 23-26 |
| `ConfigService.ConfigModel` | `core/Piranha.Manager/Services/ConfigService.cs` | 32-56 |
| `ConfigService.Save` | `core/Piranha.Manager/Services/ConfigService.cs` | 62-83 |
| `ContentService.ContentService` | `core/Piranha.Manager/Services/ContentService.cs` | 32-36 |
| `ContentService.GetListAsync` | `core/Piranha.Manager/Services/ContentService.cs` | 43-77 |
| `ContentService.GetByIdAsync` | `core/Piranha.Manager/Services/ContentService.cs` | 85-114 |
| `ContentService.CreateAsync` | `core/Piranha.Manager/Services/ContentService.cs` | 121-145 |
| `ContentService.Task` | `core/Piranha.Manager/Services/ContentService.cs` | 319-322 |
| `ContentService.Transform` | `core/Piranha.Manager/Services/ContentService.cs` | 329-569 |
| `ContentTypeService.ContentTypeService` | `core/Piranha.Manager/Services/ContentTypeService.cs` | 30-34 |
| `ContentTypeService.BlockListModel` | `core/Piranha.Manager/Services/ContentTypeService.cs` | 93-155 |
| `ContentTypeService.CreateContentRegionAsync` | `core/Piranha.Manager/Services/ContentTypeService.cs` | 163-172 |
| `ContentTypeService.CreatePageRegionAsync` | `core/Piranha.Manager/Services/ContentTypeService.cs` | 180-189 |
| `ContentTypeService.CreatePostRegionAsync` | `core/Piranha.Manager/Services/ContentTypeService.cs` | 197-206 |
| `ContentTypeService.CreateSiteRegionAsync` | `core/Piranha.Manager/Services/ContentTypeService.cs` | 214-223 |
| `ContentTypeService.CreateRegionAsync` | `core/Piranha.Manager/Services/ContentTypeService.cs` | 231-274 |
| `ContentTypeService.CreateBlockAsync` | `core/Piranha.Manager/Services/ContentTypeService.cs` | 281-371 |
| `ContentTypeService.PopulateFieldOptions` | `core/Piranha.Manager/Services/ContentTypeService.cs` | 378-388 |
| `ContentUtils.GetBlockFields` | `core/Piranha.Manager/Services/ContentUtils.cs` | 26-70 |
| `ContentUtils.Block` | `core/Piranha.Manager/Services/ContentUtils.cs` | 72-89 |
| `LanguageService.LanguageService` | `core/Piranha.Manager/Services/LanguageService.cs` | 24-27 |
| `LanguageService.Get` | `core/Piranha.Manager/Services/LanguageService.cs` | 33-39 |
| `LanguageService.Delete` | `core/Piranha.Manager/Services/LanguageService.cs` | 58-77 |
| `LanguageService.Save` | `core/Piranha.Manager/Services/LanguageService.cs` | 84-112 |
| `MediaService.MediaService` | `core/Piranha.Manager/Services/MediaService.cs` | 25-28 |
| `MediaService.GetById` | `core/Piranha.Manager/Services/MediaService.cs` | 35-58 |
| `MediaService.GetFolderBreadCrumb` | `core/Piranha.Manager/Services/MediaService.cs` | 66-71 |
| `MediaService.GetFolderBreadCrumbReversed` | `core/Piranha.Manager/Services/MediaService.cs` | 79-105 |
| `MediaService.GetList` | `core/Piranha.Manager/Services/MediaService.cs` | 116-199 |
| `MediaService.Task` | `core/Piranha.Manager/Services/MediaService.cs` | 201-218 |
| `MediaService.DeleteFolder` | `core/Piranha.Manager/Services/MediaService.cs` | 220-230 |
| `MediaService.SaveMedia` | `core/Piranha.Manager/Services/MediaService.cs` | 237-260 |
| `MediaService.SaveMeta` | `core/Piranha.Manager/Services/MediaService.cs` | 267-288 |
| `MediaService.DeleteMedia` | `core/Piranha.Manager/Services/MediaService.cs` | 290-300 |
| `ModuleService.ModuleListModel` | `core/Piranha.Manager/Services/ModuleService.cs` | 21-38 |
| `PageService.PageService` | `core/Piranha.Manager/Services/PageService.cs` | 36-41 |
| `PageService.GetList` | `core/Piranha.Manager/Services/PageService.cs` | 47-74 |
| `PageService.GetPageStructure` | `core/Piranha.Manager/Services/PageService.cs` | 81-100 |
| `PageService.GetArchivePages` | `core/Piranha.Manager/Services/PageService.cs` | 102-123 |
| `PageService.GetSiteList` | `core/Piranha.Manager/Services/PageService.cs` | 131-151 |
| `PageService.GetArchiveList` | `core/Piranha.Manager/Services/PageService.cs` | 159-179 |
| `PageService.GetSitemap` | `core/Piranha.Manager/Services/PageService.cs` | 185-188 |
| `PageService.Create` | `core/Piranha.Manager/Services/PageService.cs` | 190-207 |
| `PageService.CreateRelative` | `core/Piranha.Manager/Services/PageService.cs` | 209-232 |
| `PageService.Copy` | `core/Piranha.Manager/Services/PageService.cs` | 234-256 |
| `PageService.CopyRelative` | `core/Piranha.Manager/Services/PageService.cs` | 258-282 |
| `PageService.GetById` | `core/Piranha.Manager/Services/PageService.cs` | 284-309 |
| `PageService.Detach` | `core/Piranha.Manager/Services/PageService.cs` | 311-328 |
| `PageService.Task` | `core/Piranha.Manager/Services/PageService.cs` | 523-526 |
| `PageService.MovePages` | `core/Piranha.Manager/Services/PageService.cs` | 533-549 |
| `PageService.GetPosition` | `core/Piranha.Manager/Services/PageService.cs` | 551-570 |
| `PageService.MapRecursive` | `core/Piranha.Manager/Services/PageService.cs` | 572-597 |
| `PageService.PageEditModel` | `core/Piranha.Manager/Services/PageService.cs` | 599-870 |
| `PageService.ParsePublishedDate` | `core/Piranha.Manager/Services/PageService.cs` | 872-885 |
| `PostService.PostService` | `core/Piranha.Manager/Services/PostService.cs` | 29-33 |
| `PostService.GetArchiveMap` | `core/Piranha.Manager/Services/PostService.cs` | 35-112 |
| `PostService.GetList` | `core/Piranha.Manager/Services/PostService.cs` | 114-179 |
| `PostService.GetById` | `core/Piranha.Manager/Services/PostService.cs` | 181-213 |
| `PostService.Create` | `core/Piranha.Manager/Services/PostService.cs` | 215-241 |
| `PostService.Task` | `core/Piranha.Manager/Services/PostService.cs` | 435-438 |
| `PostService.PostEditModel` | `core/Piranha.Manager/Services/PostService.cs` | 440-702 |
| `SiteService.SiteService` | `core/Piranha.Manager/Services/SiteService.cs` | 33-37 |
| `SiteService.GetById` | `core/Piranha.Manager/Services/SiteService.cs` | 44-56 |
| `SiteService.GetContentById` | `core/Piranha.Manager/Services/SiteService.cs` | 63-76 |
| `SiteService.Create` | `core/Piranha.Manager/Services/SiteService.cs` | 83-91 |
| `SiteService.Task` | `core/Piranha.Manager/Services/SiteService.cs` | 208-211 |
| `SiteService.SiteEditModel` | `core/Piranha.Manager/Services/SiteService.cs` | 213-232 |
| `SiteService.SiteContentEditModel` | `core/Piranha.Manager/Services/SiteService.cs` | 234-331 |
| `isAspectSelected` | `core/Piranha.Manager/assets/src/js/components/blocks/image-block.vue` | 90-92 |
| `v` | `core/Piranha.Manager/assets/src/js/components/fields/data-select-field.vue` | 18-18 |
| `mounted` | `core/Piranha.Manager/assets/src/js/piranha.contentedit.js` | 81-83 |
| `beforeDestroy` | `core/Piranha.Manager/assets/src/js/piranha.contentedit.js` | 84-86 |
| `doHotKeys` | `core/Piranha.Manager/assets/src/js/piranha.contentedit.js` | 172-180 |
| `refreshLanguageList` | `core/Piranha.Manager/assets/src/js/piranha.languageedit.js` | 177-181 |
| `i` | `core/Piranha.Manager/assets/src/js/piranha.media.js` | 268-268 |
| `mounted` | `core/Piranha.Manager/assets/src/js/piranha.pageedit.js` | 101-103 |
| `beforeDestroy` | `core/Piranha.Manager/assets/src/js/piranha.pageedit.js` | 104-106 |
| `doHotKeys` | `core/Piranha.Manager/assets/src/js/piranha.pageedit.js` | 226-234 |
| `filterRecursive` | `core/Piranha.Manager/assets/src/js/piranha.pagepicker.js` | 27-42 |
| `mounted` | `core/Piranha.Manager/assets/src/js/piranha.postedit.js` | 97-99 |
| `beforeDestroy` | `core/Piranha.Manager/assets/src/js/piranha.postedit.js` | 100-102 |
| `doHotKeys` | `core/Piranha.Manager/assets/src/js/piranha.postedit.js` | 186-194 |
| `refreshLanguageList` | `core/Piranha.Manager/assets/src/js/piranha.siteedit.js` | 246-257 |
| `getOrigin` | `core/Piranha.Manager/assets/src/js/piranha.utils.js` | 6-8 |
| `vueCompile` | `core/Piranha.Manager/gulpfile.js` | 21-91 |
| `s` | `core/Piranha.Manager/gulpfile.js` | 40-44 |

## `core/Piranha.Manager.LocalAuth`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `LoginModel` | `core/Piranha.Manager.LocalAuth/Areas/Manager/Pages/Login.cshtml.cs` | 21-111 | 91 | 3 |
| `LoginModel.InputModel` | `core/Piranha.Manager.LocalAuth/Areas/Manager/Pages/Login.cshtml.cs` | 60-74 | 15 | 0 |
| `LogoutModel` | `core/Piranha.Manager.LocalAuth/Areas/Manager/Pages/Logout.cshtml.cs` | 20-42 | 23 | 2 |
| `ISecurity` | `core/Piranha.Manager.LocalAuth/ISecurity.cs` | 16-33 | 18 | 2 |
| `LoginResult` | `core/Piranha.Manager.LocalAuth/LoginResult.cs` | 16-30 | 15 | 0 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `LoginModel.LoginModel` | `core/Piranha.Manager.LocalAuth/Areas/Manager/Pages/Login.cshtml.cs` | 31-35 |
| `LoginModel.OnGet` | `core/Piranha.Manager.LocalAuth/Areas/Manager/Pages/Login.cshtml.cs` | 80-88 |
| `LoginModel.OnPostAsync` | `core/Piranha.Manager.LocalAuth/Areas/Manager/Pages/Login.cshtml.cs` | 94-110 |
| `LogoutModel.LogoutModel` | `core/Piranha.Manager.LocalAuth/Areas/Manager/Pages/Logout.cshtml.cs` | 28-31 |
| `LogoutModel.OnGet` | `core/Piranha.Manager.LocalAuth/Areas/Manager/Pages/Logout.cshtml.cs` | 36-41 |
| `ISecurity.SignIn` | `core/Piranha.Manager.LocalAuth/ISecurity.cs` | 26-26 |
| `ISecurity.Task` | `core/Piranha.Manager.LocalAuth/ISecurity.cs` | 32-32 |

## `core/Piranha.Manager.Localization`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `Alias` | `core/Piranha.Manager.Localization/Alias.cs` | 13-13 | 1 | 0 |
| `Comment` | `core/Piranha.Manager.Localization/Comment.cs` | 13-13 | 1 | 0 |
| `Config` | `core/Piranha.Manager.Localization/Config.cs` | 13-13 | 1 | 0 |
| `Content` | `core/Piranha.Manager.Localization/Content.cs` | 13-13 | 1 | 0 |
| `General` | `core/Piranha.Manager.Localization/General.cs` | 13-13 | 1 | 0 |
| `Language` | `core/Piranha.Manager.Localization/Language.cs` | 13-13 | 1 | 0 |
| `ManagerLocalizer` | `core/Piranha.Manager.Localization/ManagerLocalizer.cs` | 15-117 | 103 | 1 |
| `Media` | `core/Piranha.Manager.Localization/Media.cs` | 13-13 | 1 | 0 |
| `Menu` | `core/Piranha.Manager.Localization/Menu.cs` | 13-13 | 1 | 0 |
| `Module` | `core/Piranha.Manager.Localization/Module.cs` | 13-13 | 1 | 0 |
| `Page` | `core/Piranha.Manager.Localization/Page.cs` | 13-13 | 1 | 0 |
| `Post` | `core/Piranha.Manager.Localization/Post.cs` | 13-13 | 1 | 0 |
| `Security` | `core/Piranha.Manager.Localization/Security.cs` | 13-13 | 1 | 0 |
| `Site` | `core/Piranha.Manager.Localization/Site.cs` | 13-13 | 1 | 0 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `ManagerLocalizer.ManagerLocalizer` | `core/Piranha.Manager.Localization/ManagerLocalizer.cs` | 88-116 |

## `core/Piranha.Manager.TinyMCE`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `TinyMCEExtensions` | `core/Piranha.Manager.TinyMCE/Extensions/TinyMCEExtensions.cs` | 19-55 | 37 | 2 |
| `TinyMCEStartupExtensions` | `core/Piranha.Manager.TinyMCE/Extensions/TinyMCEStartupExtensions.cs` | 17-42 | 26 | 2 |
| `Module` | `core/Piranha.Manager.TinyMCE/Module.cs` | 19-69 | 51 | 2 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `TinyMCEExtensions.IServiceCollection` | `core/Piranha.Manager.TinyMCE/Extensions/TinyMCEExtensions.cs` | 26-32 |
| `TinyMCEExtensions.IApplicationBuilder` | `core/Piranha.Manager.TinyMCE/Extensions/TinyMCEExtensions.cs` | 39-54 |
| `TinyMCEStartupExtensions.PiranhaServiceBuilder` | `core/Piranha.Manager.TinyMCE/Extensions/TinyMCEStartupExtensions.cs` | 24-29 |
| `TinyMCEStartupExtensions.PiranhaApplicationBuilder` | `core/Piranha.Manager.TinyMCE/Extensions/TinyMCEStartupExtensions.cs` | 36-41 |
| `Module.Module` | `core/Piranha.Manager.TinyMCE/Module.cs` | 59-63 |
| `Module.Init` | `core/Piranha.Manager.TinyMCE/Module.cs` | 68-68 |

## `core/Piranha.WebApi`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `WebApiModuleExtensions` | `core/Piranha.WebApi/Extensions/WebApiModuleExtensions.cs` | 15-74 | 60 | 2 |
| `MediaApiController` | `core/Piranha.WebApi/MediaApiController.cs` | 16-91 | 76 | 4 |
| `Module` | `core/Piranha.WebApi/Module.cs` | 16-93 | 78 | 2 |
| `PageApiController` | `core/Piranha.WebApi/PageApiController.cs` | 17-156 | 140 | 7 |
| `Permissions` | `core/Piranha.WebApi/Permissions.cs` | 16-22 | 7 | 0 |
| `PostApiController` | `core/Piranha.WebApi/PostApiController.cs` | 17-116 | 100 | 5 |
| `SitemapApiController` | `core/Piranha.WebApi/SitemapApiController.cs` | 16-52 | 37 | 2 |
| `WebApiOptions` | `core/Piranha.WebApi/WebApiOptions.cs` | 13-20 | 8 | 0 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `WebApiModuleExtensions.PiranhaServiceBuilder` | `core/Piranha.WebApi/Extensions/WebApiModuleExtensions.cs` | 23-29 |
| `WebApiModuleExtensions.IServiceCollection` | `core/Piranha.WebApi/Extensions/WebApiModuleExtensions.cs` | 37-73 |
| `MediaApiController.MediaApiController` | `core/Piranha.WebApi/MediaApiController.cs` | 28-32 |
| `MediaApiController.GetById` | `core/Piranha.WebApi/MediaApiController.cs` | 39-51 |
| `MediaApiController.GetByFolderId` | `core/Piranha.WebApi/MediaApiController.cs` | 60-72 |
| `MediaApiController.GetStructure` | `core/Piranha.WebApi/MediaApiController.cs` | 78-90 |
| `Module.Module` | `core/Piranha.WebApi/Module.cs` | 75-80 |
| `Module.Init` | `core/Piranha.WebApi/Module.cs` | 85-92 |
| `PageApiController.PageApiController` | `core/Piranha.WebApi/PageApiController.cs` | 29-33 |
| `PageApiController.GetById` | `core/Piranha.WebApi/PageApiController.cs` | 41-53 |
| `PageApiController.GetBySlug` | `core/Piranha.WebApi/PageApiController.cs` | 61-73 |
| `PageApiController.GetBySlugAndSite` | `core/Piranha.WebApi/PageApiController.cs` | 82-94 |
| `PageApiController.GetInfoById` | `core/Piranha.WebApi/PageApiController.cs` | 102-114 |
| `PageApiController.GetInfoBySlug` | `core/Piranha.WebApi/PageApiController.cs` | 122-134 |
| `PageApiController.GetInfoBySlugAndSite` | `core/Piranha.WebApi/PageApiController.cs` | 143-155 |
| `PostApiController.PostApiController` | `core/Piranha.WebApi/PostApiController.cs` | 29-33 |
| `PostApiController.GetById` | `core/Piranha.WebApi/PostApiController.cs` | 41-53 |
| `PostApiController.GetBySlugAndArchive` | `core/Piranha.WebApi/PostApiController.cs` | 62-74 |
| `PostApiController.GetInfoById` | `core/Piranha.WebApi/PostApiController.cs` | 82-94 |
| `PostApiController.GetInfoBySlugAndSite` | `core/Piranha.WebApi/PostApiController.cs` | 103-115 |
| `SitemapApiController.SitemapApiController` | `core/Piranha.WebApi/SitemapApiController.cs` | 28-32 |
| `SitemapApiController.GetById` | `core/Piranha.WebApi/SitemapApiController.cs` | 39-51 |

## `data/Piranha.Data.EF`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `Alias` | `data/Piranha.Data.EF/Data/Alias.cs` | 13-21 | 9 | 0 |
| `Block` | `data/Piranha.Data.EF/Data/Block.cs` | 16-40 | 25 | 0 |
| `BlockBase` | `data/Piranha.Data.EF/Data/BlockBase.cs` | 16-39 | 24 | 0 |
| `BlockField` | `data/Piranha.Data.EF/Data/BlockField.cs` | 18-26 | 9 | 0 |
| `BlockFieldBase` | `data/Piranha.Data.EF/Data/BlockFieldBase.cs` | 16-51 | 36 | 0 |
| `Category` | `data/Piranha.Data.EF/Data/Category.cs` | 15-29 | 15 | 0 |
| `Comment` | `data/Piranha.Data.EF/Data/Comment.cs` | 13-57 | 45 | 0 |
| `Content` | `data/Piranha.Data.EF/Data/Content.cs` | 13-103 | 91 | 2 |
| `ContentBase` | `data/Piranha.Data.EF/Data/ContentBase.cs` | 13-40 | 28 | 0 |
| `ContentBlock` | `data/Piranha.Data.EF/Data/ContentBlock.cs` | 18-36 | 19 | 0 |
| `ContentBlockField` | `data/Piranha.Data.EF/Data/ContentBlockField.cs` | 18-63 | 46 | 2 |
| `ContentBlockFieldTranslation` | `data/Piranha.Data.EF/Data/ContentBlockFieldTranslation.cs` | 13-40 | 28 | 0 |
| `ContentField` | `data/Piranha.Data.EF/Data/ContentField.cs` | 15-65 | 51 | 2 |
| `ContentFieldBase` | `data/Piranha.Data.EF/Data/ContentFieldBase.cs` | 13-45 | 33 | 0 |
| `ContentFieldTranslation` | `data/Piranha.Data.EF/Data/ContentFieldTranslation.cs` | 13-40 | 28 | 0 |
| `ContentGroup` | `data/Piranha.Data.EF/Data/ContentGroup.cs` | 13-25 | 13 | 0 |
| `ContentRevisionBase` | `data/Piranha.Data.EF/Data/ContentRevisionBase.cs` | 15-45 | 31 | 1 |
| `ContentTaxonomy` | `data/Piranha.Data.EF/Data/ContentTaxonomy.cs` | 15-38 | 24 | 0 |
| `ContentTranslation` | `data/Piranha.Data.EF/Data/ContentTranslation.cs` | 13-50 | 38 | 0 |
| `ContentType` | `data/Piranha.Data.EF/Data/ContentType.cs` | 13-20 | 8 | 0 |
| `ContentTypeBase` | `data/Piranha.Data.EF/Data/ContentTypeBase.cs` | 13-40 | 28 | 0 |
| `ICategorized` | `data/Piranha.Data.EF/Data/ICategorized.cs` | 16-22 | 7 | 0 |
| `IContentBlock` | `data/Piranha.Data.EF/Data/IContentBlock.cs` | 16-37 | 22 | 0 |
| `ITranslatable` | `data/Piranha.Data.EF/Data/ITranslatable.cs` | 16-27 | 12 | 2 |
| `Language` | `data/Piranha.Data.EF/Data/Language.cs` | 13-35 | 23 | 0 |
| `Media` | `data/Piranha.Data.EF/Data/Media.cs` | 15-118 | 104 | 2 |
| `MediaFolder` | `data/Piranha.Data.EF/Data/MediaFolder.cs` | 13-20 | 8 | 0 |
| `MediaVersion` | `data/Piranha.Data.EF/Data/MediaVersion.cs` | 15-29 | 15 | 0 |
| `Page` | `data/Piranha.Data.EF/Data/Page.cs` | 13-118 | 106 | 0 |
| `PageBlock` | `data/Piranha.Data.EF/Data/PageBlock.cs` | 18-57 | 40 | 0 |
| `PageComment` | `data/Piranha.Data.EF/Data/PageComment.cs` | 13-25 | 13 | 0 |
| `PageField` | `data/Piranha.Data.EF/Data/PageField.cs` | 15-28 | 14 | 0 |
| `PagePermission` | `data/Piranha.Data.EF/Data/PagePermission.cs` | 15-23 | 9 | 0 |
| `PageRevision` | `data/Piranha.Data.EF/Data/PageRevision.cs` | 13-25 | 13 | 0 |
| `PageType` | `data/Piranha.Data.EF/Data/PageType.cs` | 13-14 | 2 | 0 |
| `Param` | `data/Piranha.Data.EF/Data/Param.cs` | 16-17 | 2 | 0 |
| `Post` | `data/Piranha.Data.EF/Data/Post.cs` | 13-95 | 83 | 0 |
| `PostBlock` | `data/Piranha.Data.EF/Data/PostBlock.cs` | 18-57 | 40 | 0 |
| `PostComment` | `data/Piranha.Data.EF/Data/PostComment.cs` | 13-25 | 13 | 0 |
| `PostField` | `data/Piranha.Data.EF/Data/PostField.cs` | 15-28 | 14 | 0 |
| `PostPermission` | `data/Piranha.Data.EF/Data/PostPermissions.cs` | 15-23 | 9 | 0 |
| `PostRevision` | `data/Piranha.Data.EF/Data/PostRevision.cs` | 13-25 | 13 | 0 |
| `PostTag` | `data/Piranha.Data.EF/Data/PostTag.cs` | 15-38 | 24 | 0 |
| `PostType` | `data/Piranha.Data.EF/Data/PostType.cs` | 13-14 | 2 | 0 |
| `RoutedContentBase` | `data/Piranha.Data.EF/Data/RoutedContentBase.cs` | 13-76 | 64 | 0 |
| `Site` | `data/Piranha.Data.EF/Data/Site.cs` | 13-66 | 54 | 0 |
| `SiteField` | `data/Piranha.Data.EF/Data/SiteField.cs` | 13-25 | 13 | 0 |
| `SiteType` | `data/Piranha.Data.EF/Data/SiteType.cs` | 13-14 | 2 | 0 |
| `Tag` | `data/Piranha.Data.EF/Data/Tag.cs` | 15-29 | 15 | 0 |
| `Taxonomy` | `data/Piranha.Data.EF/Data/Taxonomy.cs` | 13-25 | 13 | 0 |
| `TaxonomyBase` | `data/Piranha.Data.EF/Data/TaxonomyBase.cs` | 13-40 | 28 | 0 |
| `TaxonomyType` | `data/Piranha.Data.EF/Data/TaxonomyType.cs` | 16-21 | 6 | 0 |
| `Db` | `data/Piranha.Data.EF/Db.cs` | 16-550 | 535 | 3 |
| `PiranhaEFExtensions` | `data/Piranha.Data.EF/Extensions/PiranhaEFExtensions.cs` | 17-93 | 77 | 2 |
| `IDb` | `data/Piranha.Data.EF/IDb.cs` | 18-229 | 212 | 3 |
| `DataModelMapper` | `data/Piranha.Data.EF/Mapping/DataModelMapper.cs` | 15-391 | 377 | 13 |
| `Module` | `data/Piranha.Data.EF/Module.cs` | 18-54 | 37 | 1 |
| `AliasRepository` | `data/Piranha.Data.EF/Repositories/AliasRepository.cs` | 16-172 | 157 | 6 |
| `ArchiveRepository` | `data/Piranha.Data.EF/Repositories/ArchiveRepository.cs` | 15-83 | 69 | 4 |
| `ContentGroupRepository` | `data/Piranha.Data.EF/Repositories/ContentGroupRepository.cs` | 18-111 | 94 | 4 |
| `ContentRepository` | `data/Piranha.Data.EF/Repositories/ContentRepository.cs` | 17-617 | 601 | 11 |
| `ContentTypeRepository` | `data/Piranha.Data.EF/Repositories/ContentTypeRepository.cs` | 17-133 | 117 | 5 |
| `LanguageRepository` | `data/Piranha.Data.EF/Repositories/LanguageRepository.cs` | 16-132 | 117 | 5 |
| `MediaRepository` | `data/Piranha.Data.EF/Repositories/MediaRepository.cs` | 18-324 | 307 | 9 |
| `MediaRepository.FolderCount` | `data/Piranha.Data.EF/Repositories/MediaRepository.cs` | 20-24 | 5 | 0 |
| `PageRepository` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 18-980 | 963 | 18 |
| `PageTypeRepository` | `data/Piranha.Data.EF/Repositories/PageTypeRepository.cs` | 17-111 | 95 | 4 |
| `ParamRepository` | `data/Piranha.Data.EF/Repositories/ParamRepository.cs` | 16-137 | 122 | 5 |
| `PostRepository` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 18-1093 | 1076 | 19 |
| `PostTypeRepository` | `data/Piranha.Data.EF/Repositories/PostTypeRepository.cs` | 17-111 | 95 | 4 |
| `SiteRepository` | `data/Piranha.Data.EF/Repositories/SiteRepository.cs` | 20-392 | 373 | 9 |
| `SiteTypeRepository` | `data/Piranha.Data.EF/Repositories/SiteTypeRepository.cs` | 17-110 | 94 | 4 |
| `IContentService` | `data/Piranha.Data.EF/Services/IContentService.cs` | 20-77 | 58 | 4 |
| `IContentServiceFactory` | `data/Piranha.Data.EF/Services/IContentServiceFactory.cs` | 16-50 | 35 | 5 |
| `ContentService` | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 20-860 | 841 | 15 |
| `ContentServiceFactory` | `data/Piranha.Data.EF/Services/Internal/ContentServiceFactory.cs` | 14-59 | 46 | 6 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `Content.SetTranslation` | `data/Piranha.Data.EF/Data/Content.cs` | 73-92 |
| `Content.GetTranslation` | `data/Piranha.Data.EF/Data/Content.cs` | 99-102 |
| `ContentBlockField.SetTranslation` | `data/Piranha.Data.EF/Data/ContentBlockField.cs` | 38-52 |
| `ContentBlockField.GetTranslation` | `data/Piranha.Data.EF/Data/ContentBlockField.cs` | 59-62 |
| `ContentField.SetTranslation` | `data/Piranha.Data.EF/Data/ContentField.cs` | 40-54 |
| `ContentField.GetTranslation` | `data/Piranha.Data.EF/Data/ContentField.cs` | 61-64 |
| `ContentRevisionBase.T` | `data/Piranha.Data.EF/Data/ContentRevisionBase.cs` | 39-44 |
| `ITranslatable.SetTranslation` | `data/Piranha.Data.EF/Data/ITranslatable.cs` | 24-24 |
| `ITranslatable.GetTranslation` | `data/Piranha.Data.EF/Data/ITranslatable.cs` | 26-26 |
| `Media.DeSerializeProperties` | `data/Piranha.Data.EF/Data/Media.cs` | 91-106 |
| `Media.SerializeProperties` | `data/Piranha.Data.EF/Data/Media.cs` | 108-117 |
| `Db.Db` | `data/Piranha.Data.EF/Db.cs` | 228-245 |
| `Db.OnModelCreating` | `data/Piranha.Data.EF/Db.cs` | 251-457 |
| `Db.Seed` | `data/Piranha.Data.EF/Db.cs` | 462-549 |
| `PiranhaEFExtensions.PiranhaServiceBuilder` | `data/Piranha.Data.EF/Extensions/PiranhaEFExtensions.cs` | 29-36 |
| `PiranhaEFExtensions.IServiceCollection` | `data/Piranha.Data.EF/Extensions/PiranhaEFExtensions.cs` | 65-92 |
| `IDb.Set` | `data/Piranha.Data.EF/IDb.cs` | 218-218 |
| `IDb.SaveChanges` | `data/Piranha.Data.EF/IDb.cs` | 223-223 |
| `IDb.SaveChangesAsync` | `data/Piranha.Data.EF/IDb.cs` | 228-228 |
| `DataModelMapper.MapToModel` | `data/Piranha.Data.EF/Mapping/DataModelMapper.cs` | 17-38 |
| `DataModelMapper.MapToData` | `data/Piranha.Data.EF/Mapping/DataModelMapper.cs` | 40-61 |
| `DataModelMapper.Map` | `data/Piranha.Data.EF/Mapping/DataModelMapper.cs` | 195-199 |
| `DataModelMapper.MapContentBase` | `data/Piranha.Data.EF/Mapping/DataModelMapper.cs` | 210-215 |
| `DataModelMapper.MapRoutedContentBase` | `data/Piranha.Data.EF/Mapping/DataModelMapper.cs` | 242-281 |
| `DataModelMapper.ImageField` | `data/Piranha.Data.EF/Mapping/DataModelMapper.cs` | 288-291 |
| `DataModelMapper.ToTaxonomy` | `data/Piranha.Data.EF/Mapping/DataModelMapper.cs` | 315-324 |
| `DataModelMapper.GetPrimaryImageId` | `data/Piranha.Data.EF/Mapping/DataModelMapper.cs` | 326-335 |
| `DataModelMapper.GetExcerpt` | `data/Piranha.Data.EF/Mapping/DataModelMapper.cs` | 337-346 |
| `DataModelMapper.GetRedirectUrl` | `data/Piranha.Data.EF/Mapping/DataModelMapper.cs` | 348-357 |
| `DataModelMapper.GetRedirectType` | `data/Piranha.Data.EF/Mapping/DataModelMapper.cs` | 359-368 |
| `DataModelMapper.GetEnableComments` | `data/Piranha.Data.EF/Mapping/DataModelMapper.cs` | 370-379 |
| `DataModelMapper.GetCloseCommentsAfterDays` | `data/Piranha.Data.EF/Mapping/DataModelMapper.cs` | 381-390 |
| `Module.Init` | `data/Piranha.Data.EF/Module.cs` | 53-53 |
| `AliasRepository.AliasRepository` | `data/Piranha.Data.EF/Repositories/AliasRepository.cs` | 24-27 |
| `AliasRepository.GetAll` | `data/Piranha.Data.EF/Repositories/AliasRepository.cs` | 34-53 |
| `AliasRepository.GetById` | `data/Piranha.Data.EF/Repositories/AliasRepository.cs` | 60-76 |
| `AliasRepository.GetByAliasUrl` | `data/Piranha.Data.EF/Repositories/AliasRepository.cs` | 84-100 |
| `AliasRepository.GetByRedirectUrl` | `data/Piranha.Data.EF/Repositories/AliasRepository.cs` | 108-125 |
| `AliasRepository.Task` | `data/Piranha.Data.EF/Repositories/AliasRepository.cs` | 160-171 |
| `ArchiveRepository.ArchiveRepository` | `data/Piranha.Data.EF/Repositories/ArchiveRepository.cs` | 26-29 |
| `ArchiveRepository.GetPostCount` | `data/Piranha.Data.EF/Repositories/ArchiveRepository.cs` | 31-35 |
| `ArchiveRepository.GetPosts` | `data/Piranha.Data.EF/Repositories/ArchiveRepository.cs` | 37-46 |
| `ArchiveRepository.GetQuery` | `data/Piranha.Data.EF/Repositories/ArchiveRepository.cs` | 48-82 |
| `ContentGroupRepository.ContentGroupRepository` | `data/Piranha.Data.EF/Repositories/ContentGroupRepository.cs` | 26-29 |
| `ContentGroupRepository.GetAllAsync` | `data/Piranha.Data.EF/Repositories/ContentGroupRepository.cs` | 35-49 |
| `ContentGroupRepository.GetByIdAsync` | `data/Piranha.Data.EF/Repositories/ContentGroupRepository.cs` | 56-68 |
| `ContentGroupRepository.Task` | `data/Piranha.Data.EF/Repositories/ContentGroupRepository.cs` | 99-110 |
| `ContentRepository.ContentRepository` | `data/Piranha.Data.EF/Repositories/ContentRepository.cs` | 27-31 |
| `ContentRepository.GetAll` | `data/Piranha.Data.EF/Repositories/ContentRepository.cs` | 39-56 |
| `ContentRepository.GetById` | `data/Piranha.Data.EF/Repositories/ContentRepository.cs` | 65-77 |
| `ContentRepository.GetAllCategories` | `data/Piranha.Data.EF/Repositories/ContentRepository.cs` | 84-87 |
| `ContentRepository.GetAllTags` | `data/Piranha.Data.EF/Repositories/ContentRepository.cs` | 94-97 |
| `ContentRepository.GetTranslationStatusById` | `data/Piranha.Data.EF/Repositories/ContentRepository.cs` | 105-124 |
| `ContentRepository.GetTranslationStatusByGroup` | `data/Piranha.Data.EF/Repositories/ContentRepository.cs` | 132-187 |
| `ContentRepository.GetAllTaxonomies` | `data/Piranha.Data.EF/Repositories/ContentRepository.cs` | 489-510 |
| `ContentRepository.GetTranslationStatus` | `data/Piranha.Data.EF/Repositories/ContentRepository.cs` | 512-558 |
| `ContentRepository.GetQuery` | `data/Piranha.Data.EF/Repositories/ContentRepository.cs` | 564-575 |
| `ContentRepository.Task` | `data/Piranha.Data.EF/Repositories/ContentRepository.cs` | 582-616 |
| `ContentTypeRepository.ContentTypeRepository` | `data/Piranha.Data.EF/Repositories/ContentTypeRepository.cs` | 25-28 |
| `ContentTypeRepository.GetAll` | `data/Piranha.Data.EF/Repositories/ContentTypeRepository.cs` | 34-48 |
| `ContentTypeRepository.GetByGroup` | `data/Piranha.Data.EF/Repositories/ContentTypeRepository.cs` | 55-70 |
| `ContentTypeRepository.GetById` | `data/Piranha.Data.EF/Repositories/ContentTypeRepository.cs` | 77-89 |
| `ContentTypeRepository.Task` | `data/Piranha.Data.EF/Repositories/ContentTypeRepository.cs` | 121-132 |
| `LanguageRepository.LanguageRepository` | `data/Piranha.Data.EF/Repositories/LanguageRepository.cs` | 24-27 |
| `LanguageRepository.GetAll` | `data/Piranha.Data.EF/Repositories/LanguageRepository.cs` | 33-47 |
| `LanguageRepository.GetById` | `data/Piranha.Data.EF/Repositories/LanguageRepository.cs` | 54-68 |
| `LanguageRepository.GetDefault` | `data/Piranha.Data.EF/Repositories/LanguageRepository.cs` | 74-88 |
| `LanguageRepository.Task` | `data/Piranha.Data.EF/Repositories/LanguageRepository.cs` | 120-131 |
| `MediaRepository.MediaRepository` | `data/Piranha.Data.EF/Repositories/MediaRepository.cs` | 32-35 |
| `MediaRepository.GetAll` | `data/Piranha.Data.EF/Repositories/MediaRepository.cs` | 42-49 |
| `MediaRepository.CountAll` | `data/Piranha.Data.EF/Repositories/MediaRepository.cs` | 56-59 |
| `MediaRepository.GetAllFolders` | `data/Piranha.Data.EF/Repositories/MediaRepository.cs` | 67-74 |
| `MediaRepository.GetById` | `data/Piranha.Data.EF/Repositories/MediaRepository.cs` | 94-98 |
| `MediaRepository.GetFolderById` | `data/Piranha.Data.EF/Repositories/MediaRepository.cs` | 105-115 |
| `MediaRepository.GetStructure` | `data/Piranha.Data.EF/Repositories/MediaRepository.cs` | 121-142 |
| `MediaRepository.Task` | `data/Piranha.Data.EF/Repositories/MediaRepository.cs` | 278-289 |
| `MediaRepository.Sort` | `data/Piranha.Data.EF/Repositories/MediaRepository.cs` | 299-323 |
| `PageRepository.PageRepository` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 28-32 |
| `PageRepository.GetAll` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 39-49 |
| `PageRepository.GetAllBlogs` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 56-66 |
| `PageRepository.GetAllDrafts` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 74-83 |
| `PageRepository.GetAllPendingComments` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 107-111 |
| `PageRepository.GetStartpage` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 119-130 |
| `PageRepository.GetById` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 138-149 |
| `PageRepository.GetByIds` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 157-170 |
| `PageRepository.GetBySlug` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 179-190 |
| `PageRepository.GetDraftById` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 198-221 |
| `PageRepository.Move` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 231-253 |
| `PageRepository.GetCommentById` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 260-276 |
| `PageRepository.Delete` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 385-429 |
| `PageRepository.GetAllComments` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 485-533 |
| `PageRepository.Save` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 540-892 |
| `PageRepository.GetQuery` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 899-918 |
| `PageRepository.Task` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 925-960 |
| `PageRepository.MovePages` | `data/Piranha.Data.EF/Repositories/PageRepository.cs` | 970-979 |
| `PageTypeRepository.PageTypeRepository` | `data/Piranha.Data.EF/Repositories/PageTypeRepository.cs` | 25-28 |
| `PageTypeRepository.GetAll` | `data/Piranha.Data.EF/Repositories/PageTypeRepository.cs` | 34-48 |
| `PageTypeRepository.GetById` | `data/Piranha.Data.EF/Repositories/PageTypeRepository.cs` | 55-67 |
| `PageTypeRepository.Task` | `data/Piranha.Data.EF/Repositories/PageTypeRepository.cs` | 99-110 |
| `ParamRepository.ParamRepository` | `data/Piranha.Data.EF/Repositories/ParamRepository.cs` | 24-27 |
| `ParamRepository.GetAll` | `data/Piranha.Data.EF/Repositories/ParamRepository.cs` | 33-49 |
| `ParamRepository.GetById` | `data/Piranha.Data.EF/Repositories/ParamRepository.cs` | 56-70 |
| `ParamRepository.GetByKey` | `data/Piranha.Data.EF/Repositories/ParamRepository.cs` | 77-91 |
| `ParamRepository.Task` | `data/Piranha.Data.EF/Repositories/ParamRepository.cs` | 125-136 |
| `PostRepository.PostRepository` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 28-32 |
| `PostRepository.GetAll` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 41-64 |
| `PostRepository.GetAllBySiteId` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 71-82 |
| `PostRepository.GetAllCategories` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 89-103 |
| `PostRepository.GetAllTags` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 110-124 |
| `PostRepository.GetAllDrafts` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 132-141 |
| `PostRepository.GetAllPendingComments` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 165-169 |
| `PostRepository.GetById` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 177-188 |
| `PostRepository.GetBySlug` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 197-209 |
| `PostRepository.GetDraftById` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 217-240 |
| `PostRepository.GetCount` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 247-252 |
| `PostRepository.GetCategoryBySlug` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 260-270 |
| `PostRepository.GetCategoryById` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 277-287 |
| `PostRepository.GetTagBySlug` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 295-305 |
| `PostRepository.GetTagById` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 312-322 |
| `PostRepository.GetCommentById` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 329-345 |
| `PostRepository.GetAllComments` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 543-591 |
| `PostRepository.GetQuery` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 1030-1050 |
| `PostRepository.Task` | `data/Piranha.Data.EF/Repositories/PostRepository.cs` | 1057-1092 |
| `PostTypeRepository.PostTypeRepository` | `data/Piranha.Data.EF/Repositories/PostTypeRepository.cs` | 25-28 |
| `PostTypeRepository.GetAll` | `data/Piranha.Data.EF/Repositories/PostTypeRepository.cs` | 34-48 |
| `PostTypeRepository.GetById` | `data/Piranha.Data.EF/Repositories/PostTypeRepository.cs` | 55-67 |
| `PostTypeRepository.Task` | `data/Piranha.Data.EF/Repositories/PostTypeRepository.cs` | 99-110 |
| `SiteRepository.SiteRepository` | `data/Piranha.Data.EF/Repositories/SiteRepository.cs` | 30-34 |
| `SiteRepository.GetAll` | `data/Piranha.Data.EF/Repositories/SiteRepository.cs` | 40-77 |
| `SiteRepository.GetById` | `data/Piranha.Data.EF/Repositories/SiteRepository.cs` | 84-116 |
| `SiteRepository.GetByInternalId` | `data/Piranha.Data.EF/Repositories/SiteRepository.cs` | 123-155 |
| `SiteRepository.GetDefault` | `data/Piranha.Data.EF/Repositories/SiteRepository.cs` | 161-193 |
| `SiteRepository.GetContentById` | `data/Piranha.Data.EF/Repositories/SiteRepository.cs` | 211-236 |
| `SiteRepository.GetSitemap` | `data/Piranha.Data.EF/Repositories/SiteRepository.cs` | 244-260 |
| `SiteRepository.Task` | `data/Piranha.Data.EF/Repositories/SiteRepository.cs` | 351-362 |
| `SiteRepository.Sort` | `data/Piranha.Data.EF/Repositories/SiteRepository.cs` | 371-391 |
| `SiteTypeRepository.SiteTypeRepository` | `data/Piranha.Data.EF/Repositories/SiteTypeRepository.cs` | 25-28 |
| `SiteTypeRepository.GetAll` | `data/Piranha.Data.EF/Repositories/SiteTypeRepository.cs` | 34-48 |
| `SiteTypeRepository.GetById` | `data/Piranha.Data.EF/Repositories/SiteTypeRepository.cs` | 55-67 |
| `SiteTypeRepository.Task` | `data/Piranha.Data.EF/Repositories/SiteTypeRepository.cs` | 99-109 |
| `IContentService.TransformAsync` | `data/Piranha.Data.EF/Services/IContentService.cs` | 34-35 |
| `IContentService.TContent` | `data/Piranha.Data.EF/Services/IContentService.cs` | 45-46 |
| `IContentService.TransformBlocks` | `data/Piranha.Data.EF/Services/IContentService.cs` | 68-68 |
| `IContentService.TransformContentBlocks` | `data/Piranha.Data.EF/Services/IContentService.cs` | 76-76 |
| `IContentServiceFactory.Create` | `data/Piranha.Data.EF/Services/IContentServiceFactory.cs` | 22-25 |
| `IContentServiceFactory.CreateContentService` | `data/Piranha.Data.EF/Services/IContentServiceFactory.cs` | 31-31 |
| `IContentServiceFactory.CreatePageService` | `data/Piranha.Data.EF/Services/IContentServiceFactory.cs` | 37-37 |
| `IContentServiceFactory.CreatePostService` | `data/Piranha.Data.EF/Services/IContentServiceFactory.cs` | 43-43 |
| `IContentServiceFactory.CreateSiteService` | `data/Piranha.Data.EF/Services/IContentServiceFactory.cs` | 49-49 |
| `ContentService.ContentService` | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 33-36 |
| `ContentService.TransformAsync` | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 39-164 |
| `ContentService.TContent` | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 167-260 |
| `ContentService.TransformBlocks` | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 374-430 |
| `ContentService.TransformContentBlocks` | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 433-510 |
| `ContentService.IEnumerable` | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 519-534 |
| `ContentService.GetRegion` | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 543-553 |
| `ContentService.HasRegion` | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 562-572 |
| `ContentService.MapRegion` | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 583-652 |
| `ContentService.SetSimpleValue` | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 662-678 |
| `ContentService.AddSimpleValue` | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 688-704 |
| `ContentService.SetComplexValue` | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 715-741 |
| `ContentService.Task` | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 752-793 |
| `ContentService.DeserializeValue` | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 822-835 |
| `ContentService.GetComplexValue` | `data/Piranha.Data.EF/Services/Internal/ContentService.cs` | 843-859 |
| `ContentServiceFactory.ContentServiceFactory` | `data/Piranha.Data.EF/Services/Internal/ContentServiceFactory.cs` | 22-25 |
| `ContentServiceFactory.Create` | `data/Piranha.Data.EF/Services/Internal/ContentServiceFactory.cs` | 28-34 |
| `ContentServiceFactory.CreateContentService` | `data/Piranha.Data.EF/Services/Internal/ContentServiceFactory.cs` | 37-40 |
| `ContentServiceFactory.CreatePageService` | `data/Piranha.Data.EF/Services/Internal/ContentServiceFactory.cs` | 43-46 |
| `ContentServiceFactory.CreatePostService` | `data/Piranha.Data.EF/Services/Internal/ContentServiceFactory.cs` | 49-52 |
| `ContentServiceFactory.CreateSiteService` | `data/Piranha.Data.EF/Services/Internal/ContentServiceFactory.cs` | 55-58 |

## `data/Piranha.Data.EF.MySql`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `DbFactory` | `data/Piranha.Data.EF.MySql/DbFactory.cs` | 22-38 | 17 | 1 |
| `InitialCreate` | `data/Piranha.Data.EF.MySql/Migrations/20171129204436_InitialCreate.Designer.cs` | 14-272 | 259 | 1 |
| `InitialCreate` | `data/Piranha.Data.EF.MySql/Migrations/20171129204436_InitialCreate.cs` | 8-230 | 223 | 2 |
| `AddBlogging` | `data/Piranha.Data.EF.MySql/Migrations/20171215130248_AddBlogging.Designer.cs` | 14-500 | 487 | 1 |
| `AddBlogging` | `data/Piranha.Data.EF.MySql/Migrations/20171215130248_AddBlogging.cs` | 8-230 | 223 | 2 |
| `AddMediaVersions` | `data/Piranha.Data.EF.MySql/Migrations/20180124170844_AddMediaVersions.Designer.cs` | 14-533 | 520 | 1 |
| `AddMediaVersions` | `data/Piranha.Data.EF.MySql/Migrations/20180124170844_AddMediaVersions.cs` | 8-64 | 57 | 2 |
| `AddAliases` | `data/Piranha.Data.EF.MySql/Migrations/20180203063923_AddAliases.Designer.cs` | 14-570 | 557 | 1 |
| `AddAliases` | `data/Piranha.Data.EF.MySql/Migrations/20180203063923_AddAliases.cs` | 8-48 | 41 | 2 |
| `AddCLRContentType` | `data/Piranha.Data.EF.MySql/Migrations/20180331212736_AddCLRContentType.Designer.cs` | 14-576 | 563 | 1 |
| `AddCLRContentType` | `data/Piranha.Data.EF.MySql/Migrations/20180331212736_AddCLRContentType.cs` | 8-36 | 29 | 2 |
| `AddBlocks` | `data/Piranha.Data.EF.MySql/Migrations/20180424093712_AddBlocks.Designer.cs` | 14-668 | 655 | 1 |
| `AddBlocks` | `data/Piranha.Data.EF.MySql/Migrations/20180424093712_AddBlocks.cs` | 8-106 | 99 | 2 |
| `AddOriginalPageIdToPage` | `data/Piranha.Data.EF.MySql/Migrations/20180430082044_AddOriginalPageIdToPage.Designer.cs` | 15-672 | 658 | 1 |
| `AddOriginalPageIdToPage` | `data/Piranha.Data.EF.MySql/Migrations/20180430082044_AddOriginalPageIdToPage.cs` | 7-23 | 17 | 2 |
| `AddPostBlocks` | `data/Piranha.Data.EF.MySql/Migrations/20180514215842_AddPostBlocks.Designer.cs` | 14-704 | 691 | 1 |
| `AddPostBlocks` | `data/Piranha.Data.EF.MySql/Migrations/20180514215842_AddPostBlocks.cs` | 8-56 | 49 | 2 |
| `AddSiteContent` | `data/Piranha.Data.EF.MySql/Migrations/20180529100047_AddSiteContent.Designer.cs` | 14-765 | 752 | 1 |
| `AddSiteContent` | `data/Piranha.Data.EF.MySql/Migrations/20180529100047_AddSiteContent.cs` | 8-75 | 68 | 2 |
| `AddMediaVersionExtension` | `data/Piranha.Data.EF.MySql/Migrations/20180531092411_AddMediaVersionExtension.Designer.cs` | 11-765 | 755 | 1 |
| `AddMediaVersionExtension` | `data/Piranha.Data.EF.MySql/Migrations/20180531092411_AddMediaVersionExtension.cs` | 6-24 | 19 | 2 |
| `AddBlockParentId` | `data/Piranha.Data.EF.MySql/Migrations/20180611095956_AddBlockParentId.Designer.cs` | 11-769 | 759 | 1 |
| `AddBlockParentId` | `data/Piranha.Data.EF.MySql/Migrations/20180611095956_AddBlockParentId.cs` | 7-33 | 27 | 2 |
| `AddSiteContentLastModified` | `data/Piranha.Data.EF.MySql/Migrations/20181016205919_AddSiteContentLastModified.Designer.cs` | 11-771 | 761 | 1 |
| `AddSiteContentLastModified` | `data/Piranha.Data.EF.MySql/Migrations/20181016205919_AddSiteContentLastModified.cs` | 7-24 | 18 | 2 |
| `AddSiteCulture` | `data/Piranha.Data.EF.MySql/Migrations/20181019125207_AddSiteCulture.Designer.cs` | 11-774 | 764 | 1 |
| `AddSiteCulture` | `data/Piranha.Data.EF.MySql/Migrations/20181019125207_AddSiteCulture.cs` | 6-24 | 19 | 2 |
| `MoveBlockParentId` | `data/Piranha.Data.EF.MySql/Migrations/20190516105914_MoveBlockParentId.Designer.cs` | 11-776 | 766 | 1 |
| `MoveBlockParentId` | `data/Piranha.Data.EF.MySql/Migrations/20190516105914_MoveBlockParentId.cs` | 7-24 | 18 | 2 |
| `AddPageRevisions` | `data/Piranha.Data.EF.MySql/Migrations/20190528064439_AddPageRevisions.Designer.cs` | 11-802 | 792 | 1 |
| `AddPageRevisions` | `data/Piranha.Data.EF.MySql/Migrations/20190528064439_AddPageRevisions.cs` | 7-43 | 37 | 2 |
| `AddPostRevisions` | `data/Piranha.Data.EF.MySql/Migrations/20190712055600_AddPostRevisions.Designer.cs` | 11-828 | 818 | 1 |
| `AddPostRevisions` | `data/Piranha.Data.EF.MySql/Migrations/20190712055600_AddPostRevisions.cs` | 7-43 | 37 | 2 |
| `AddComments` | `data/Piranha.Data.EF.MySql/Migrations/20200217163541_AddComments.Designer.cs` | 11-1188 | 1178 | 1 |
| `AddComments` | `data/Piranha.Data.EF.MySql/Migrations/20200217163541_AddComments.cs` | 7-212 | 206 | 2 |
| `AddPostInformation` | `data/Piranha.Data.EF.MySql/Migrations/20200306083932_AddPostInformation.Designer.cs` | 11-1194 | 1184 | 1 |
| `AddPostInformation` | `data/Piranha.Data.EF.MySql/Migrations/20200306083932_AddPostInformation.cs` | 7-33 | 27 | 2 |
| `AddPageInformation` | `data/Piranha.Data.EF.MySql/Migrations/20200517213814_AddPageInformation.Designer.cs` | 11-1200 | 1190 | 1 |
| `AddPageInformation` | `data/Piranha.Data.EF.MySql/Migrations/20200517213814_AddPageInformation.cs` | 7-51 | 45 | 2 |
| `AddSiteLogo` | `data/Piranha.Data.EF.MySql/Migrations/20200622075002_AddSiteLogo.Designer.cs` | 11-1203 | 1193 | 1 |
| `AddSiteLogo` | `data/Piranha.Data.EF.MySql/Migrations/20200622075002_AddSiteLogo.cs` | 7-24 | 18 | 2 |
| `AddOgFields` | `data/Piranha.Data.EF.MySql/Migrations/20200810081648_AddOgFields.Designer.cs` | 11-1233 | 1223 | 1 |
| `AddOgFields` | `data/Piranha.Data.EF.MySql/Migrations/20200810081648_AddOgFields.cs` | 7-95 | 89 | 2 |
| `AddGenericContent` | `data/Piranha.Data.EF.MySql/Migrations/20201222063921_AddGenericContent.Designer.cs` | 11-1722 | 1712 | 1 |
| `AddGenericContent` | `data/Piranha.Data.EF.MySql/Migrations/20201222063921_AddGenericContent.cs` | 7-366 | 360 | 2 |
| `AddContentBlocks` | `data/Piranha.Data.EF.MySql/Migrations/20210406113237_AddContentBlocks.Designer.cs` | 11-1856 | 1846 | 1 |
| `AddContentBlocks` | `data/Piranha.Data.EF.MySql/Migrations/20210406113237_AddContentBlocks.cs` | 7-119 | 113 | 2 |
| `AddTranslationLastModified` | `data/Piranha.Data.EF.MySql/Migrations/20210429141742_AddTranslationLastModified.Designer.cs` | 11-1859 | 1849 | 1 |
| `AddTranslationLastModified` | `data/Piranha.Data.EF.MySql/Migrations/20210429141742_AddTranslationLastModified.cs` | 7-26 | 20 | 2 |
| `DbModelSnapshot` | `data/Piranha.Data.EF.MySql/Migrations/DbModelSnapshot.cs` | 11-1859 | 1849 | 1 |
| `MySqlDb` | `data/Piranha.Data.EF.MySql/MySqlDb.cs` | 16-26 | 11 | 1 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `DbFactory.MySqlDb` | `data/Piranha.Data.EF.MySql/DbFactory.cs` | 30-37 |
| `InitialCreate.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20171129204436_InitialCreate.Designer.cs` | 18-271 |
| `InitialCreate.Up` | `data/Piranha.Data.EF.MySql/Migrations/20171129204436_InitialCreate.cs` | 11-205 |
| `InitialCreate.Down` | `data/Piranha.Data.EF.MySql/Migrations/20171129204436_InitialCreate.cs` | 207-229 |
| `AddBlogging.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20171215130248_AddBlogging.Designer.cs` | 18-499 |
| `AddBlogging.Up` | `data/Piranha.Data.EF.MySql/Migrations/20171215130248_AddBlogging.cs` | 11-204 |
| `AddBlogging.Down` | `data/Piranha.Data.EF.MySql/Migrations/20171215130248_AddBlogging.cs` | 206-229 |
| `AddMediaVersions.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20180124170844_AddMediaVersions.Designer.cs` | 18-532 |
| `AddMediaVersions.Up` | `data/Piranha.Data.EF.MySql/Migrations/20180124170844_AddMediaVersions.cs` | 11-49 |
| `AddMediaVersions.Down` | `data/Piranha.Data.EF.MySql/Migrations/20180124170844_AddMediaVersions.cs` | 51-63 |
| `AddAliases.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20180203063923_AddAliases.Designer.cs` | 18-569 |
| `AddAliases.Up` | `data/Piranha.Data.EF.MySql/Migrations/20180203063923_AddAliases.cs` | 11-41 |
| `AddAliases.Down` | `data/Piranha.Data.EF.MySql/Migrations/20180203063923_AddAliases.cs` | 43-47 |
| `AddCLRContentType.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20180331212736_AddCLRContentType.Designer.cs` | 18-575 |
| `AddCLRContentType.Up` | `data/Piranha.Data.EF.MySql/Migrations/20180331212736_AddCLRContentType.cs` | 11-24 |
| `AddCLRContentType.Down` | `data/Piranha.Data.EF.MySql/Migrations/20180331212736_AddCLRContentType.cs` | 26-35 |
| `AddBlocks.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20180424093712_AddBlocks.Designer.cs` | 18-667 |
| `AddBlocks.Up` | `data/Piranha.Data.EF.MySql/Migrations/20180424093712_AddBlocks.cs` | 11-93 |
| `AddBlocks.Down` | `data/Piranha.Data.EF.MySql/Migrations/20180424093712_AddBlocks.cs` | 95-105 |
| `AddOriginalPageIdToPage.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20180430082044_AddOriginalPageIdToPage.Designer.cs` | 20-671 |
| `AddOriginalPageIdToPage.Up` | `data/Piranha.Data.EF.MySql/Migrations/20180430082044_AddOriginalPageIdToPage.cs` | 9-15 |
| `AddOriginalPageIdToPage.Down` | `data/Piranha.Data.EF.MySql/Migrations/20180430082044_AddOriginalPageIdToPage.cs` | 17-22 |
| `AddPostBlocks.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20180514215842_AddPostBlocks.Designer.cs` | 18-703 |
| `AddPostBlocks.Up` | `data/Piranha.Data.EF.MySql/Migrations/20180514215842_AddPostBlocks.cs` | 11-49 |
| `AddPostBlocks.Down` | `data/Piranha.Data.EF.MySql/Migrations/20180514215842_AddPostBlocks.cs` | 51-55 |
| `AddSiteContent.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20180529100047_AddSiteContent.Designer.cs` | 18-764 |
| `AddSiteContent.Up` | `data/Piranha.Data.EF.MySql/Migrations/20180529100047_AddSiteContent.cs` | 11-61 |
| `AddSiteContent.Down` | `data/Piranha.Data.EF.MySql/Migrations/20180529100047_AddSiteContent.cs` | 63-74 |
| `AddMediaVersionExtension.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20180531092411_AddMediaVersionExtension.Designer.cs` | 15-764 |
| `AddMediaVersionExtension.Up` | `data/Piranha.Data.EF.MySql/Migrations/20180531092411_AddMediaVersionExtension.cs` | 9-16 |
| `AddMediaVersionExtension.Down` | `data/Piranha.Data.EF.MySql/Migrations/20180531092411_AddMediaVersionExtension.cs` | 18-23 |
| `AddBlockParentId.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20180611095956_AddBlockParentId.Designer.cs` | 15-768 |
| `AddBlockParentId.Up` | `data/Piranha.Data.EF.MySql/Migrations/20180611095956_AddBlockParentId.cs` | 10-21 |
| `AddBlockParentId.Down` | `data/Piranha.Data.EF.MySql/Migrations/20180611095956_AddBlockParentId.cs` | 23-32 |
| `AddSiteContentLastModified.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20181016205919_AddSiteContentLastModified.Designer.cs` | 15-770 |
| `AddSiteContentLastModified.Up` | `data/Piranha.Data.EF.MySql/Migrations/20181016205919_AddSiteContentLastModified.cs` | 10-16 |
| `AddSiteContentLastModified.Down` | `data/Piranha.Data.EF.MySql/Migrations/20181016205919_AddSiteContentLastModified.cs` | 18-23 |
| `AddSiteCulture.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20181019125207_AddSiteCulture.Designer.cs` | 15-773 |
| `AddSiteCulture.Up` | `data/Piranha.Data.EF.MySql/Migrations/20181019125207_AddSiteCulture.cs` | 9-16 |
| `AddSiteCulture.Down` | `data/Piranha.Data.EF.MySql/Migrations/20181019125207_AddSiteCulture.cs` | 18-23 |
| `MoveBlockParentId.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20190516105914_MoveBlockParentId.Designer.cs` | 15-775 |
| `MoveBlockParentId.Up` | `data/Piranha.Data.EF.MySql/Migrations/20190516105914_MoveBlockParentId.cs` | 10-16 |
| `MoveBlockParentId.Down` | `data/Piranha.Data.EF.MySql/Migrations/20190516105914_MoveBlockParentId.cs` | 18-23 |
| `AddPageRevisions.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20190528064439_AddPageRevisions.Designer.cs` | 15-801 |
| `AddPageRevisions.Up` | `data/Piranha.Data.EF.MySql/Migrations/20190528064439_AddPageRevisions.cs` | 10-36 |
| `AddPageRevisions.Down` | `data/Piranha.Data.EF.MySql/Migrations/20190528064439_AddPageRevisions.cs` | 38-42 |
| `AddPostRevisions.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20190712055600_AddPostRevisions.Designer.cs` | 15-827 |
| `AddPostRevisions.Up` | `data/Piranha.Data.EF.MySql/Migrations/20190712055600_AddPostRevisions.cs` | 10-36 |
| `AddPostRevisions.Down` | `data/Piranha.Data.EF.MySql/Migrations/20190712055600_AddPostRevisions.cs` | 38-42 |
| `AddComments.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20200217163541_AddComments.Designer.cs` | 15-1187 |
| `AddComments.Up` | `data/Piranha.Data.EF.MySql/Migrations/20200217163541_AddComments.cs` | 10-160 |
| `AddComments.Down` | `data/Piranha.Data.EF.MySql/Migrations/20200217163541_AddComments.cs` | 162-211 |
| `AddPostInformation.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20200306083932_AddPostInformation.Designer.cs` | 15-1193 |
| `AddPostInformation.Up` | `data/Piranha.Data.EF.MySql/Migrations/20200306083932_AddPostInformation.cs` | 10-21 |
| `AddPostInformation.Down` | `data/Piranha.Data.EF.MySql/Migrations/20200306083932_AddPostInformation.cs` | 23-32 |
| `AddPageInformation.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20200517213814_AddPageInformation.Designer.cs` | 15-1199 |
| `AddPageInformation.Up` | `data/Piranha.Data.EF.MySql/Migrations/20200517213814_AddPageInformation.cs` | 10-30 |
| `AddPageInformation.Down` | `data/Piranha.Data.EF.MySql/Migrations/20200517213814_AddPageInformation.cs` | 32-50 |
| `AddSiteLogo.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20200622075002_AddSiteLogo.Designer.cs` | 15-1202 |
| `AddSiteLogo.Up` | `data/Piranha.Data.EF.MySql/Migrations/20200622075002_AddSiteLogo.cs` | 10-16 |
| `AddSiteLogo.Down` | `data/Piranha.Data.EF.MySql/Migrations/20200622075002_AddSiteLogo.cs` | 18-23 |
| `AddOgFields.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20200810081648_AddOgFields.Designer.cs` | 15-1232 |
| `AddOgFields.Up` | `data/Piranha.Data.EF.MySql/Migrations/20200810081648_AddOgFields.cs` | 10-59 |
| `AddOgFields.Down` | `data/Piranha.Data.EF.MySql/Migrations/20200810081648_AddOgFields.cs` | 61-94 |
| `AddGenericContent.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20201222063921_AddGenericContent.Designer.cs` | 15-1721 |
| `AddGenericContent.Up` | `data/Piranha.Data.EF.MySql/Migrations/20201222063921_AddGenericContent.cs` | 10-299 |
| `AddGenericContent.Down` | `data/Piranha.Data.EF.MySql/Migrations/20201222063921_AddGenericContent.cs` | 301-365 |
| `AddContentBlocks.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20210406113237_AddContentBlocks.Designer.cs` | 15-1855 |
| `AddContentBlocks.Up` | `data/Piranha.Data.EF.MySql/Migrations/20210406113237_AddContentBlocks.cs` | 10-102 |
| `AddContentBlocks.Down` | `data/Piranha.Data.EF.MySql/Migrations/20210406113237_AddContentBlocks.cs` | 104-118 |
| `AddTranslationLastModified.BuildTargetModel` | `data/Piranha.Data.EF.MySql/Migrations/20210429141742_AddTranslationLastModified.Designer.cs` | 15-1858 |
| `AddTranslationLastModified.Up` | `data/Piranha.Data.EF.MySql/Migrations/20210429141742_AddTranslationLastModified.cs` | 10-18 |
| `AddTranslationLastModified.Down` | `data/Piranha.Data.EF.MySql/Migrations/20210429141742_AddTranslationLastModified.cs` | 20-25 |
| `DbModelSnapshot.BuildModel` | `data/Piranha.Data.EF.MySql/Migrations/DbModelSnapshot.cs` | 15-1858 |
| `MySqlDb.MySqlDb` | `data/Piranha.Data.EF.MySql/MySqlDb.cs` | 23-25 |

## `data/Piranha.Data.EF.PostgreSql`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `DbFactory` | `data/Piranha.Data.EF.PostgreSql/DbFactory.cs` | 23-37 | 15 | 1 |
| `InitialCreate` | `data/Piranha.Data.EF.PostgreSql/Migrations/20171129204436_InitialCreate.Designer.cs` | 14-272 | 259 | 1 |
| `InitialCreate` | `data/Piranha.Data.EF.PostgreSql/Migrations/20171129204436_InitialCreate.cs` | 8-230 | 223 | 2 |
| `AddBlogging` | `data/Piranha.Data.EF.PostgreSql/Migrations/20171215130248_AddBlogging.Designer.cs` | 14-500 | 487 | 1 |
| `AddBlogging` | `data/Piranha.Data.EF.PostgreSql/Migrations/20171215130248_AddBlogging.cs` | 8-230 | 223 | 2 |
| `AddMediaVersions` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180124170844_AddMediaVersions.Designer.cs` | 14-533 | 520 | 1 |
| `AddMediaVersions` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180124170844_AddMediaVersions.cs` | 8-64 | 57 | 2 |
| `AddAliases` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180203063923_AddAliases.Designer.cs` | 14-570 | 557 | 1 |
| `AddAliases` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180203063923_AddAliases.cs` | 8-48 | 41 | 2 |
| `AddCLRContentType` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180331212736_AddCLRContentType.Designer.cs` | 14-576 | 563 | 1 |
| `AddCLRContentType` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180331212736_AddCLRContentType.cs` | 8-36 | 29 | 2 |
| `AddBlocks` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180424093712_AddBlocks.Designer.cs` | 14-668 | 655 | 1 |
| `AddBlocks` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180424093712_AddBlocks.cs` | 8-106 | 99 | 2 |
| `AddOriginalPageIdToPage` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180430082044_AddOriginalPageIdToPage.Designer.cs` | 15-672 | 658 | 1 |
| `AddOriginalPageIdToPage` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180430082044_AddOriginalPageIdToPage.cs` | 7-23 | 17 | 2 |
| `AddPostBlocks` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180514215842_AddPostBlocks.Designer.cs` | 14-704 | 691 | 1 |
| `AddPostBlocks` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180514215842_AddPostBlocks.cs` | 8-56 | 49 | 2 |
| `AddSiteContent` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180529100047_AddSiteContent.Designer.cs` | 14-765 | 752 | 1 |
| `AddSiteContent` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180529100047_AddSiteContent.cs` | 8-75 | 68 | 2 |
| `AddMediaVersionExtension` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180531092411_AddMediaVersionExtension.Designer.cs` | 11-765 | 755 | 1 |
| `AddMediaVersionExtension` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180531092411_AddMediaVersionExtension.cs` | 6-24 | 19 | 2 |
| `AddBlockParentId` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180611095956_AddBlockParentId.Designer.cs` | 11-769 | 759 | 1 |
| `AddBlockParentId` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180611095956_AddBlockParentId.cs` | 7-33 | 27 | 2 |
| `AddSiteContentLastModified` | `data/Piranha.Data.EF.PostgreSql/Migrations/20181016205919_AddSiteContentLastModified.Designer.cs` | 11-771 | 761 | 1 |
| `AddSiteContentLastModified` | `data/Piranha.Data.EF.PostgreSql/Migrations/20181016205919_AddSiteContentLastModified.cs` | 7-24 | 18 | 2 |
| `AddSiteCulture` | `data/Piranha.Data.EF.PostgreSql/Migrations/20181019125207_AddSiteCulture.Designer.cs` | 11-774 | 764 | 1 |
| `AddSiteCulture` | `data/Piranha.Data.EF.PostgreSql/Migrations/20181019125207_AddSiteCulture.cs` | 6-24 | 19 | 2 |
| `MoveBlockParentId` | `data/Piranha.Data.EF.PostgreSql/Migrations/20190516105914_MoveBlockParentId.Designer.cs` | 11-776 | 766 | 1 |
| `MoveBlockParentId` | `data/Piranha.Data.EF.PostgreSql/Migrations/20190516105914_MoveBlockParentId.cs` | 7-24 | 18 | 2 |
| `AddPageRevisions` | `data/Piranha.Data.EF.PostgreSql/Migrations/20190528064439_AddPageRevisions.Designer.cs` | 11-802 | 792 | 1 |
| `AddPageRevisions` | `data/Piranha.Data.EF.PostgreSql/Migrations/20190528064439_AddPageRevisions.cs` | 7-43 | 37 | 2 |
| `AddPostRevisions` | `data/Piranha.Data.EF.PostgreSql/Migrations/20190712055600_AddPostRevisions.Designer.cs` | 11-828 | 818 | 1 |
| `AddPostRevisions` | `data/Piranha.Data.EF.PostgreSql/Migrations/20190712055600_AddPostRevisions.cs` | 7-43 | 37 | 2 |
| `AddComments` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200220090946_AddComments.Designer.cs` | 12-1190 | 1179 | 1 |
| `AddComments` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200220090946_AddComments.cs` | 7-212 | 206 | 2 |
| `AddPostInformation` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200503064322_AddPostInformation.Designer.cs` | 12-1196 | 1185 | 1 |
| `AddPostInformation` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200503064322_AddPostInformation.cs` | 7-33 | 27 | 2 |
| `AddPageInformation` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200517214107_AddPageInformation.Designer.cs` | 12-1202 | 1191 | 1 |
| `AddPageInformation` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200517214107_AddPageInformation.cs` | 7-51 | 45 | 2 |
| `AddSiteLogo` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200622080300_AddSiteLogo.Designer.cs` | 12-1205 | 1194 | 1 |
| `AddSiteLogo` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200622080300_AddSiteLogo.cs` | 7-24 | 18 | 2 |
| `AddOgFields` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200810082042_AddOgFields.Designer.cs` | 12-1235 | 1224 | 1 |
| `AddOgFields` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200810082042_AddOgFields.cs` | 7-95 | 89 | 2 |
| `AddGenericContent` | `data/Piranha.Data.EF.PostgreSql/Migrations/20201222064130_AddGenericContent.Designer.cs` | 12-1724 | 1713 | 1 |
| `AddGenericContent` | `data/Piranha.Data.EF.PostgreSql/Migrations/20201222064130_AddGenericContent.cs` | 7-366 | 360 | 2 |
| `AddContentBlocks` | `data/Piranha.Data.EF.PostgreSql/Migrations/20210406113524_AddContentBlocks.Designer.cs` | 12-1858 | 1847 | 1 |
| `AddContentBlocks` | `data/Piranha.Data.EF.PostgreSql/Migrations/20210406113524_AddContentBlocks.cs` | 7-119 | 113 | 2 |
| `AddTranslationLastModified` | `data/Piranha.Data.EF.PostgreSql/Migrations/20210429141949_AddTranslationLastModified.Designer.cs` | 12-1861 | 1850 | 1 |
| `AddTranslationLastModified` | `data/Piranha.Data.EF.PostgreSql/Migrations/20210429141949_AddTranslationLastModified.cs` | 7-26 | 20 | 2 |
| `DbModelSnapshot` | `data/Piranha.Data.EF.PostgreSql/Migrations/DbModelSnapshot.cs` | 12-1861 | 1850 | 1 |
| `PostgreSqlDb` | `data/Piranha.Data.EF.PostgreSql/PostgreSqlDb.cs` | 16-27 | 12 | 1 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `DbFactory.PostgreSqlDb` | `data/Piranha.Data.EF.PostgreSql/DbFactory.cs` | 31-36 |
| `InitialCreate.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20171129204436_InitialCreate.Designer.cs` | 18-271 |
| `InitialCreate.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20171129204436_InitialCreate.cs` | 11-205 |
| `InitialCreate.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20171129204436_InitialCreate.cs` | 207-229 |
| `AddBlogging.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20171215130248_AddBlogging.Designer.cs` | 18-499 |
| `AddBlogging.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20171215130248_AddBlogging.cs` | 11-204 |
| `AddBlogging.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20171215130248_AddBlogging.cs` | 206-229 |
| `AddMediaVersions.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180124170844_AddMediaVersions.Designer.cs` | 18-532 |
| `AddMediaVersions.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180124170844_AddMediaVersions.cs` | 11-49 |
| `AddMediaVersions.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180124170844_AddMediaVersions.cs` | 51-63 |
| `AddAliases.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180203063923_AddAliases.Designer.cs` | 18-569 |
| `AddAliases.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180203063923_AddAliases.cs` | 11-41 |
| `AddAliases.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180203063923_AddAliases.cs` | 43-47 |
| `AddCLRContentType.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180331212736_AddCLRContentType.Designer.cs` | 18-575 |
| `AddCLRContentType.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180331212736_AddCLRContentType.cs` | 11-24 |
| `AddCLRContentType.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180331212736_AddCLRContentType.cs` | 26-35 |
| `AddBlocks.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180424093712_AddBlocks.Designer.cs` | 18-667 |
| `AddBlocks.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180424093712_AddBlocks.cs` | 11-93 |
| `AddBlocks.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180424093712_AddBlocks.cs` | 95-105 |
| `AddOriginalPageIdToPage.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180430082044_AddOriginalPageIdToPage.Designer.cs` | 20-671 |
| `AddOriginalPageIdToPage.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180430082044_AddOriginalPageIdToPage.cs` | 9-15 |
| `AddOriginalPageIdToPage.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180430082044_AddOriginalPageIdToPage.cs` | 17-22 |
| `AddPostBlocks.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180514215842_AddPostBlocks.Designer.cs` | 18-703 |
| `AddPostBlocks.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180514215842_AddPostBlocks.cs` | 11-49 |
| `AddPostBlocks.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180514215842_AddPostBlocks.cs` | 51-55 |
| `AddSiteContent.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180529100047_AddSiteContent.Designer.cs` | 18-764 |
| `AddSiteContent.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180529100047_AddSiteContent.cs` | 11-61 |
| `AddSiteContent.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180529100047_AddSiteContent.cs` | 63-74 |
| `AddMediaVersionExtension.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180531092411_AddMediaVersionExtension.Designer.cs` | 15-764 |
| `AddMediaVersionExtension.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180531092411_AddMediaVersionExtension.cs` | 9-16 |
| `AddMediaVersionExtension.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180531092411_AddMediaVersionExtension.cs` | 18-23 |
| `AddBlockParentId.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180611095956_AddBlockParentId.Designer.cs` | 15-768 |
| `AddBlockParentId.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180611095956_AddBlockParentId.cs` | 10-21 |
| `AddBlockParentId.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20180611095956_AddBlockParentId.cs` | 23-32 |
| `AddSiteContentLastModified.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20181016205919_AddSiteContentLastModified.Designer.cs` | 15-770 |
| `AddSiteContentLastModified.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20181016205919_AddSiteContentLastModified.cs` | 10-16 |
| `AddSiteContentLastModified.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20181016205919_AddSiteContentLastModified.cs` | 18-23 |
| `AddSiteCulture.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20181019125207_AddSiteCulture.Designer.cs` | 15-773 |
| `AddSiteCulture.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20181019125207_AddSiteCulture.cs` | 9-16 |
| `AddSiteCulture.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20181019125207_AddSiteCulture.cs` | 18-23 |
| `MoveBlockParentId.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20190516105914_MoveBlockParentId.Designer.cs` | 15-775 |
| `MoveBlockParentId.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20190516105914_MoveBlockParentId.cs` | 10-16 |
| `MoveBlockParentId.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20190516105914_MoveBlockParentId.cs` | 18-23 |
| `AddPageRevisions.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20190528064439_AddPageRevisions.Designer.cs` | 15-801 |
| `AddPageRevisions.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20190528064439_AddPageRevisions.cs` | 10-36 |
| `AddPageRevisions.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20190528064439_AddPageRevisions.cs` | 38-42 |
| `AddPostRevisions.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20190712055600_AddPostRevisions.Designer.cs` | 15-827 |
| `AddPostRevisions.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20190712055600_AddPostRevisions.cs` | 10-36 |
| `AddPostRevisions.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20190712055600_AddPostRevisions.cs` | 38-42 |
| `AddComments.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200220090946_AddComments.Designer.cs` | 16-1189 |
| `AddComments.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200220090946_AddComments.cs` | 10-160 |
| `AddComments.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200220090946_AddComments.cs` | 162-211 |
| `AddPostInformation.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200503064322_AddPostInformation.Designer.cs` | 16-1195 |
| `AddPostInformation.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200503064322_AddPostInformation.cs` | 10-21 |
| `AddPostInformation.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200503064322_AddPostInformation.cs` | 23-32 |
| `AddPageInformation.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200517214107_AddPageInformation.Designer.cs` | 16-1201 |
| `AddPageInformation.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200517214107_AddPageInformation.cs` | 10-30 |
| `AddPageInformation.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200517214107_AddPageInformation.cs` | 32-50 |
| `AddSiteLogo.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200622080300_AddSiteLogo.Designer.cs` | 16-1204 |
| `AddSiteLogo.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200622080300_AddSiteLogo.cs` | 10-16 |
| `AddSiteLogo.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200622080300_AddSiteLogo.cs` | 18-23 |
| `AddOgFields.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200810082042_AddOgFields.Designer.cs` | 16-1234 |
| `AddOgFields.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200810082042_AddOgFields.cs` | 10-59 |
| `AddOgFields.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20200810082042_AddOgFields.cs` | 61-94 |
| `AddGenericContent.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20201222064130_AddGenericContent.Designer.cs` | 16-1723 |
| `AddGenericContent.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20201222064130_AddGenericContent.cs` | 10-299 |
| `AddGenericContent.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20201222064130_AddGenericContent.cs` | 301-365 |
| `AddContentBlocks.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20210406113524_AddContentBlocks.Designer.cs` | 16-1857 |
| `AddContentBlocks.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20210406113524_AddContentBlocks.cs` | 10-102 |
| `AddContentBlocks.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20210406113524_AddContentBlocks.cs` | 104-118 |
| `AddTranslationLastModified.BuildTargetModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/20210429141949_AddTranslationLastModified.Designer.cs` | 16-1860 |
| `AddTranslationLastModified.Up` | `data/Piranha.Data.EF.PostgreSql/Migrations/20210429141949_AddTranslationLastModified.cs` | 10-18 |
| `AddTranslationLastModified.Down` | `data/Piranha.Data.EF.PostgreSql/Migrations/20210429141949_AddTranslationLastModified.cs` | 20-25 |
| `DbModelSnapshot.BuildModel` | `data/Piranha.Data.EF.PostgreSql/Migrations/DbModelSnapshot.cs` | 16-1860 |
| `PostgreSqlDb.PostgreSqlDb` | `data/Piranha.Data.EF.PostgreSql/PostgreSqlDb.cs` | 23-26 |

## `data/Piranha.Data.EF.SQLServer`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `DbFactory` | `data/Piranha.Data.EF.SQLServer/DbFactory.cs` | 22-36 | 15 | 1 |
| `InitialCreate` | `data/Piranha.Data.EF.SQLServer/Migrations/20171129204436_InitialCreate.Designer.cs` | 14-272 | 259 | 1 |
| `InitialCreate` | `data/Piranha.Data.EF.SQLServer/Migrations/20171129204436_InitialCreate.cs` | 8-230 | 223 | 2 |
| `AddBlogging` | `data/Piranha.Data.EF.SQLServer/Migrations/20171215130248_AddBlogging.Designer.cs` | 14-500 | 487 | 1 |
| `AddBlogging` | `data/Piranha.Data.EF.SQLServer/Migrations/20171215130248_AddBlogging.cs` | 8-230 | 223 | 2 |
| `AddMediaVersions` | `data/Piranha.Data.EF.SQLServer/Migrations/20180124170844_AddMediaVersions.Designer.cs` | 14-533 | 520 | 1 |
| `AddMediaVersions` | `data/Piranha.Data.EF.SQLServer/Migrations/20180124170844_AddMediaVersions.cs` | 8-64 | 57 | 2 |
| `AddAliases` | `data/Piranha.Data.EF.SQLServer/Migrations/20180203063923_AddAliases.Designer.cs` | 14-570 | 557 | 1 |
| `AddAliases` | `data/Piranha.Data.EF.SQLServer/Migrations/20180203063923_AddAliases.cs` | 8-48 | 41 | 2 |
| `AddCLRContentType` | `data/Piranha.Data.EF.SQLServer/Migrations/20180331212736_AddCLRContentType.Designer.cs` | 14-576 | 563 | 1 |
| `AddCLRContentType` | `data/Piranha.Data.EF.SQLServer/Migrations/20180331212736_AddCLRContentType.cs` | 8-36 | 29 | 2 |
| `AddBlocks` | `data/Piranha.Data.EF.SQLServer/Migrations/20180424093712_AddBlocks.Designer.cs` | 14-668 | 655 | 1 |
| `AddBlocks` | `data/Piranha.Data.EF.SQLServer/Migrations/20180424093712_AddBlocks.cs` | 8-106 | 99 | 2 |
| `AddOriginalPageIdToPage` | `data/Piranha.Data.EF.SQLServer/Migrations/20180430082044_AddOriginalPageIdToPage.Designer.cs` | 15-672 | 658 | 1 |
| `AddOriginalPageIdToPage` | `data/Piranha.Data.EF.SQLServer/Migrations/20180430082044_AddOriginalPageIdToPage.cs` | 7-23 | 17 | 2 |
| `AddPostBlocks` | `data/Piranha.Data.EF.SQLServer/Migrations/20180514215842_AddPostBlocks.Designer.cs` | 14-704 | 691 | 1 |
| `AddPostBlocks` | `data/Piranha.Data.EF.SQLServer/Migrations/20180514215842_AddPostBlocks.cs` | 8-56 | 49 | 2 |
| `AddSiteContent` | `data/Piranha.Data.EF.SQLServer/Migrations/20180529100047_AddSiteContent.Designer.cs` | 14-765 | 752 | 1 |
| `AddSiteContent` | `data/Piranha.Data.EF.SQLServer/Migrations/20180529100047_AddSiteContent.cs` | 8-75 | 68 | 2 |
| `AddMediaVersionExtension` | `data/Piranha.Data.EF.SQLServer/Migrations/20180531092411_AddMediaVersionExtension.Designer.cs` | 11-765 | 755 | 1 |
| `AddMediaVersionExtension` | `data/Piranha.Data.EF.SQLServer/Migrations/20180531092411_AddMediaVersionExtension.cs` | 6-24 | 19 | 2 |
| `AddBlockParentId` | `data/Piranha.Data.EF.SQLServer/Migrations/20180611095956_AddBlockParentId.Designer.cs` | 11-769 | 759 | 1 |
| `AddBlockParentId` | `data/Piranha.Data.EF.SQLServer/Migrations/20180611095956_AddBlockParentId.cs` | 7-33 | 27 | 2 |
| `AddSiteContentLastModified` | `data/Piranha.Data.EF.SQLServer/Migrations/20181016205919_AddSiteContentLastModified.Designer.cs` | 11-771 | 761 | 1 |
| `AddSiteContentLastModified` | `data/Piranha.Data.EF.SQLServer/Migrations/20181016205919_AddSiteContentLastModified.cs` | 7-24 | 18 | 2 |
| `AddSiteCulture` | `data/Piranha.Data.EF.SQLServer/Migrations/20181019125207_AddSiteCulture.Designer.cs` | 11-774 | 764 | 1 |
| `AddSiteCulture` | `data/Piranha.Data.EF.SQLServer/Migrations/20181019125207_AddSiteCulture.cs` | 6-24 | 19 | 2 |
| `MoveBlockParentId` | `data/Piranha.Data.EF.SQLServer/Migrations/20190516105914_MoveBlockParentId.Designer.cs` | 11-776 | 766 | 1 |
| `MoveBlockParentId` | `data/Piranha.Data.EF.SQLServer/Migrations/20190516105914_MoveBlockParentId.cs` | 7-24 | 18 | 2 |
| `AddPageRevisions` | `data/Piranha.Data.EF.SQLServer/Migrations/20190528064439_AddPageRevisions.Designer.cs` | 11-802 | 792 | 1 |
| `AddPageRevisions` | `data/Piranha.Data.EF.SQLServer/Migrations/20190528064439_AddPageRevisions.cs` | 7-43 | 37 | 2 |
| `AddPostRevisions` | `data/Piranha.Data.EF.SQLServer/Migrations/20190712055600_AddPostRevisions.Designer.cs` | 11-828 | 818 | 1 |
| `AddPostRevisions` | `data/Piranha.Data.EF.SQLServer/Migrations/20190712055600_AddPostRevisions.cs` | 7-43 | 37 | 2 |
| `AddComments` | `data/Piranha.Data.EF.SQLServer/Migrations/20200206101843_AddComments.Designer.cs` | 12-1191 | 1180 | 1 |
| `AddComments` | `data/Piranha.Data.EF.SQLServer/Migrations/20200206101843_AddComments.cs` | 7-233 | 227 | 2 |
| `AddPostInformation` | `data/Piranha.Data.EF.SQLServer/Migrations/20200311095244_AddPostInformation.Designer.cs` | 12-1197 | 1186 | 1 |
| `AddPostInformation` | `data/Piranha.Data.EF.SQLServer/Migrations/20200311095244_AddPostInformation.cs` | 7-33 | 27 | 2 |
| `AddPageInformation` | `data/Piranha.Data.EF.SQLServer/Migrations/20200519090245_AddPageInformation.Designer.cs` | 12-1203 | 1192 | 1 |
| `AddPageInformation` | `data/Piranha.Data.EF.SQLServer/Migrations/20200519090245_AddPageInformation.cs` | 6-49 | 44 | 2 |
| `AddSiteLogo` | `data/Piranha.Data.EF.SQLServer/Migrations/20200625060542_AddSiteLogo.Designer.cs` | 12-1206 | 1195 | 1 |
| `AddSiteLogo` | `data/Piranha.Data.EF.SQLServer/Migrations/20200625060542_AddSiteLogo.cs` | 6-22 | 17 | 2 |
| `AddOgFields` | `data/Piranha.Data.EF.SQLServer/Migrations/20200812110105_AddOgFields.Designer.cs` | 12-1236 | 1225 | 1 |
| `AddOgFields` | `data/Piranha.Data.EF.SQLServer/Migrations/20200812110105_AddOgFields.cs` | 6-93 | 88 | 2 |
| `AddGenericContent` | `data/Piranha.Data.EF.SQLServer/Migrations/20201109094533_AddGenericContent.Designer.cs` | 12-1725 | 1714 | 1 |
| `AddGenericContent` | `data/Piranha.Data.EF.SQLServer/Migrations/20201109094533_AddGenericContent.cs` | 6-364 | 359 | 2 |
| `AddContentBlocks` | `data/Piranha.Data.EF.SQLServer/Migrations/20210406114503_AddContentBlocks.Designer.cs` | 12-1859 | 1848 | 1 |
| `AddContentBlocks` | `data/Piranha.Data.EF.SQLServer/Migrations/20210406114503_AddContentBlocks.cs` | 6-117 | 112 | 2 |
| `AddTranslationLastModified` | `data/Piranha.Data.EF.SQLServer/Migrations/20210430061233_AddTranslationLastModified.Designer.cs` | 12-1862 | 1851 | 1 |
| `AddTranslationLastModified` | `data/Piranha.Data.EF.SQLServer/Migrations/20210430061233_AddTranslationLastModified.cs` | 6-24 | 19 | 2 |
| `DbModelSnapshot` | `data/Piranha.Data.EF.SQLServer/Migrations/DbModelSnapshot.cs` | 11-1860 | 1850 | 1 |
| `SQLServerDb` | `data/Piranha.Data.EF.SQLServer/SQLServerDb.cs` | 16-26 | 11 | 1 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `DbFactory.SQLServerDb` | `data/Piranha.Data.EF.SQLServer/DbFactory.cs` | 30-35 |
| `InitialCreate.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20171129204436_InitialCreate.Designer.cs` | 18-271 |
| `InitialCreate.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20171129204436_InitialCreate.cs` | 11-205 |
| `InitialCreate.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20171129204436_InitialCreate.cs` | 207-229 |
| `AddBlogging.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20171215130248_AddBlogging.Designer.cs` | 18-499 |
| `AddBlogging.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20171215130248_AddBlogging.cs` | 11-204 |
| `AddBlogging.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20171215130248_AddBlogging.cs` | 206-229 |
| `AddMediaVersions.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20180124170844_AddMediaVersions.Designer.cs` | 18-532 |
| `AddMediaVersions.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20180124170844_AddMediaVersions.cs` | 11-49 |
| `AddMediaVersions.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20180124170844_AddMediaVersions.cs` | 51-63 |
| `AddAliases.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20180203063923_AddAliases.Designer.cs` | 18-569 |
| `AddAliases.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20180203063923_AddAliases.cs` | 11-41 |
| `AddAliases.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20180203063923_AddAliases.cs` | 43-47 |
| `AddCLRContentType.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20180331212736_AddCLRContentType.Designer.cs` | 18-575 |
| `AddCLRContentType.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20180331212736_AddCLRContentType.cs` | 11-24 |
| `AddCLRContentType.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20180331212736_AddCLRContentType.cs` | 26-35 |
| `AddBlocks.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20180424093712_AddBlocks.Designer.cs` | 18-667 |
| `AddBlocks.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20180424093712_AddBlocks.cs` | 11-93 |
| `AddBlocks.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20180424093712_AddBlocks.cs` | 95-105 |
| `AddOriginalPageIdToPage.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20180430082044_AddOriginalPageIdToPage.Designer.cs` | 20-671 |
| `AddOriginalPageIdToPage.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20180430082044_AddOriginalPageIdToPage.cs` | 9-15 |
| `AddOriginalPageIdToPage.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20180430082044_AddOriginalPageIdToPage.cs` | 17-22 |
| `AddPostBlocks.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20180514215842_AddPostBlocks.Designer.cs` | 18-703 |
| `AddPostBlocks.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20180514215842_AddPostBlocks.cs` | 11-49 |
| `AddPostBlocks.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20180514215842_AddPostBlocks.cs` | 51-55 |
| `AddSiteContent.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20180529100047_AddSiteContent.Designer.cs` | 18-764 |
| `AddSiteContent.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20180529100047_AddSiteContent.cs` | 11-61 |
| `AddSiteContent.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20180529100047_AddSiteContent.cs` | 63-74 |
| `AddMediaVersionExtension.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20180531092411_AddMediaVersionExtension.Designer.cs` | 15-764 |
| `AddMediaVersionExtension.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20180531092411_AddMediaVersionExtension.cs` | 9-16 |
| `AddMediaVersionExtension.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20180531092411_AddMediaVersionExtension.cs` | 18-23 |
| `AddBlockParentId.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20180611095956_AddBlockParentId.Designer.cs` | 15-768 |
| `AddBlockParentId.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20180611095956_AddBlockParentId.cs` | 10-21 |
| `AddBlockParentId.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20180611095956_AddBlockParentId.cs` | 23-32 |
| `AddSiteContentLastModified.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20181016205919_AddSiteContentLastModified.Designer.cs` | 15-770 |
| `AddSiteContentLastModified.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20181016205919_AddSiteContentLastModified.cs` | 10-16 |
| `AddSiteContentLastModified.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20181016205919_AddSiteContentLastModified.cs` | 18-23 |
| `AddSiteCulture.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20181019125207_AddSiteCulture.Designer.cs` | 15-773 |
| `AddSiteCulture.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20181019125207_AddSiteCulture.cs` | 9-16 |
| `AddSiteCulture.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20181019125207_AddSiteCulture.cs` | 18-23 |
| `MoveBlockParentId.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20190516105914_MoveBlockParentId.Designer.cs` | 15-775 |
| `MoveBlockParentId.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20190516105914_MoveBlockParentId.cs` | 10-16 |
| `MoveBlockParentId.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20190516105914_MoveBlockParentId.cs` | 18-23 |
| `AddPageRevisions.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20190528064439_AddPageRevisions.Designer.cs` | 15-801 |
| `AddPageRevisions.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20190528064439_AddPageRevisions.cs` | 10-36 |
| `AddPageRevisions.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20190528064439_AddPageRevisions.cs` | 38-42 |
| `AddPostRevisions.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20190712055600_AddPostRevisions.Designer.cs` | 15-827 |
| `AddPostRevisions.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20190712055600_AddPostRevisions.cs` | 10-36 |
| `AddPostRevisions.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20190712055600_AddPostRevisions.cs` | 38-42 |
| `AddComments.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20200206101843_AddComments.Designer.cs` | 16-1190 |
| `AddComments.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20200206101843_AddComments.cs` | 10-171 |
| `AddComments.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20200206101843_AddComments.cs` | 173-232 |
| `AddPostInformation.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20200311095244_AddPostInformation.Designer.cs` | 16-1196 |
| `AddPostInformation.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20200311095244_AddPostInformation.cs` | 10-21 |
| `AddPostInformation.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20200311095244_AddPostInformation.cs` | 23-32 |
| `AddPageInformation.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20200519090245_AddPageInformation.Designer.cs` | 16-1202 |
| `AddPageInformation.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20200519090245_AddPageInformation.cs` | 8-28 |
| `AddPageInformation.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20200519090245_AddPageInformation.cs` | 30-48 |
| `AddSiteLogo.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20200625060542_AddSiteLogo.Designer.cs` | 16-1205 |
| `AddSiteLogo.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20200625060542_AddSiteLogo.cs` | 8-14 |
| `AddSiteLogo.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20200625060542_AddSiteLogo.cs` | 16-21 |
| `AddOgFields.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20200812110105_AddOgFields.Designer.cs` | 16-1235 |
| `AddOgFields.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20200812110105_AddOgFields.cs` | 8-57 |
| `AddOgFields.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20200812110105_AddOgFields.cs` | 59-92 |
| `AddGenericContent.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20201109094533_AddGenericContent.Designer.cs` | 16-1724 |
| `AddGenericContent.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20201109094533_AddGenericContent.cs` | 8-297 |
| `AddGenericContent.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20201109094533_AddGenericContent.cs` | 299-363 |
| `AddContentBlocks.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20210406114503_AddContentBlocks.Designer.cs` | 16-1858 |
| `AddContentBlocks.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20210406114503_AddContentBlocks.cs` | 8-100 |
| `AddContentBlocks.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20210406114503_AddContentBlocks.cs` | 102-116 |
| `AddTranslationLastModified.BuildTargetModel` | `data/Piranha.Data.EF.SQLServer/Migrations/20210430061233_AddTranslationLastModified.Designer.cs` | 16-1861 |
| `AddTranslationLastModified.Up` | `data/Piranha.Data.EF.SQLServer/Migrations/20210430061233_AddTranslationLastModified.cs` | 8-16 |
| `AddTranslationLastModified.Down` | `data/Piranha.Data.EF.SQLServer/Migrations/20210430061233_AddTranslationLastModified.cs` | 18-23 |
| `DbModelSnapshot.BuildModel` | `data/Piranha.Data.EF.SQLServer/Migrations/DbModelSnapshot.cs` | 14-1859 |
| `SQLServerDb.SQLServerDb` | `data/Piranha.Data.EF.SQLServer/SQLServerDb.cs` | 23-25 |

## `data/Piranha.Data.EF.SQLite`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `DbFactory` | `data/Piranha.Data.EF.SQLite/DbFactory.cs` | 22-36 | 15 | 1 |
| `InitialCreate` | `data/Piranha.Data.EF.SQLite/Migrations/20171129204436_InitialCreate.Designer.cs` | 14-272 | 259 | 1 |
| `InitialCreate` | `data/Piranha.Data.EF.SQLite/Migrations/20171129204436_InitialCreate.cs` | 8-230 | 223 | 2 |
| `AddBlogging` | `data/Piranha.Data.EF.SQLite/Migrations/20171215130248_AddBlogging.Designer.cs` | 14-500 | 487 | 1 |
| `AddBlogging` | `data/Piranha.Data.EF.SQLite/Migrations/20171215130248_AddBlogging.cs` | 8-230 | 223 | 2 |
| `AddMediaVersions` | `data/Piranha.Data.EF.SQLite/Migrations/20180124170844_AddMediaVersions.Designer.cs` | 14-533 | 520 | 1 |
| `AddMediaVersions` | `data/Piranha.Data.EF.SQLite/Migrations/20180124170844_AddMediaVersions.cs` | 8-64 | 57 | 2 |
| `AddAliases` | `data/Piranha.Data.EF.SQLite/Migrations/20180203063923_AddAliases.Designer.cs` | 14-570 | 557 | 1 |
| `AddAliases` | `data/Piranha.Data.EF.SQLite/Migrations/20180203063923_AddAliases.cs` | 8-48 | 41 | 2 |
| `AddCLRContentType` | `data/Piranha.Data.EF.SQLite/Migrations/20180331212736_AddCLRContentType.Designer.cs` | 14-576 | 563 | 1 |
| `AddCLRContentType` | `data/Piranha.Data.EF.SQLite/Migrations/20180331212736_AddCLRContentType.cs` | 8-36 | 29 | 2 |
| `AddBlocks` | `data/Piranha.Data.EF.SQLite/Migrations/20180424093712_AddBlocks.Designer.cs` | 14-668 | 655 | 1 |
| `AddBlocks` | `data/Piranha.Data.EF.SQLite/Migrations/20180424093712_AddBlocks.cs` | 8-106 | 99 | 2 |
| `AddOriginalPageIdToPage` | `data/Piranha.Data.EF.SQLite/Migrations/20180430082044_AddOriginalPageIdToPage.Designer.cs` | 15-672 | 658 | 1 |
| `AddOriginalPageIdToPage` | `data/Piranha.Data.EF.SQLite/Migrations/20180430082044_AddOriginalPageIdToPage.cs` | 7-23 | 17 | 2 |
| `AddPostBlocks` | `data/Piranha.Data.EF.SQLite/Migrations/20180514215842_AddPostBlocks.Designer.cs` | 14-704 | 691 | 1 |
| `AddPostBlocks` | `data/Piranha.Data.EF.SQLite/Migrations/20180514215842_AddPostBlocks.cs` | 8-56 | 49 | 2 |
| `AddSiteContent` | `data/Piranha.Data.EF.SQLite/Migrations/20180529100047_AddSiteContent.Designer.cs` | 14-765 | 752 | 1 |
| `AddSiteContent` | `data/Piranha.Data.EF.SQLite/Migrations/20180529100047_AddSiteContent.cs` | 8-75 | 68 | 2 |
| `AddMediaVersionExtension` | `data/Piranha.Data.EF.SQLite/Migrations/20180531092411_AddMediaVersionExtension.Designer.cs` | 11-765 | 755 | 1 |
| `AddMediaVersionExtension` | `data/Piranha.Data.EF.SQLite/Migrations/20180531092411_AddMediaVersionExtension.cs` | 6-24 | 19 | 2 |
| `AddBlockParentId` | `data/Piranha.Data.EF.SQLite/Migrations/20180611095956_AddBlockParentId.Designer.cs` | 11-769 | 759 | 1 |
| `AddBlockParentId` | `data/Piranha.Data.EF.SQLite/Migrations/20180611095956_AddBlockParentId.cs` | 7-33 | 27 | 2 |
| `AddSiteContentLastModified` | `data/Piranha.Data.EF.SQLite/Migrations/20181016205919_AddSiteContentLastModified.Designer.cs` | 11-771 | 761 | 1 |
| `AddSiteContentLastModified` | `data/Piranha.Data.EF.SQLite/Migrations/20181016205919_AddSiteContentLastModified.cs` | 7-24 | 18 | 2 |
| `AddSiteCulture` | `data/Piranha.Data.EF.SQLite/Migrations/20181019125207_AddSiteCulture.Designer.cs` | 11-774 | 764 | 1 |
| `AddSiteCulture` | `data/Piranha.Data.EF.SQLite/Migrations/20181019125207_AddSiteCulture.cs` | 6-24 | 19 | 2 |
| `MoveBlockParentId` | `data/Piranha.Data.EF.SQLite/Migrations/20190516105914_MoveBlockParentId.Designer.cs` | 11-776 | 766 | 1 |
| `MoveBlockParentId` | `data/Piranha.Data.EF.SQLite/Migrations/20190516105914_MoveBlockParentId.cs` | 7-24 | 18 | 2 |
| `AddPageRevisions` | `data/Piranha.Data.EF.SQLite/Migrations/20190528064439_AddPageRevisions.Designer.cs` | 11-802 | 792 | 1 |
| `AddPageRevisions` | `data/Piranha.Data.EF.SQLite/Migrations/20190528064439_AddPageRevisions.cs` | 7-43 | 37 | 2 |
| `AddPostRevisions` | `data/Piranha.Data.EF.SQLite/Migrations/20190712055600_AddPostRevisions.Designer.cs` | 11-828 | 818 | 1 |
| `AddPostRevisions` | `data/Piranha.Data.EF.SQLite/Migrations/20190712055600_AddPostRevisions.cs` | 7-43 | 37 | 2 |
| `AddComments` | `data/Piranha.Data.EF.SQLite/Migrations/20200206085228_AddComments.Designer.cs` | 11-1187 | 1177 | 1 |
| `AddComments` | `data/Piranha.Data.EF.SQLite/Migrations/20200206085228_AddComments.cs` | 7-212 | 206 | 2 |
| `AddPostInformation` | `data/Piranha.Data.EF.SQLite/Migrations/20200306083211_AddPostInformation.Designer.cs` | 11-1193 | 1183 | 1 |
| `AddPostInformation` | `data/Piranha.Data.EF.SQLite/Migrations/20200306083211_AddPostInformation.cs` | 7-33 | 27 | 2 |
| `AddPageInformation` | `data/Piranha.Data.EF.SQLite/Migrations/20200517212349_AddPageInformation.Designer.cs` | 11-1199 | 1189 | 1 |
| `AddPageInformation` | `data/Piranha.Data.EF.SQLite/Migrations/20200517212349_AddPageInformation.cs` | 7-33 | 27 | 2 |
| `AddSiteLogo` | `data/Piranha.Data.EF.SQLite/Migrations/20200619065706_AddSiteLogo.Designer.cs` | 11-1202 | 1192 | 1 |
| `AddSiteLogo` | `data/Piranha.Data.EF.SQLite/Migrations/20200619065706_AddSiteLogo.cs` | 7-24 | 18 | 2 |
| `AddOgFields` | `data/Piranha.Data.EF.SQLite/Migrations/20200805065722_AddOgFields.Designer.cs` | 11-1232 | 1222 | 1 |
| `AddOgFields` | `data/Piranha.Data.EF.SQLite/Migrations/20200805065722_AddOgFields.cs` | 7-95 | 89 | 2 |
| `AddGenericContent` | `data/Piranha.Data.EF.SQLite/Migrations/20201106125402_AddGenericContent.Designer.cs` | 11-1721 | 1711 | 1 |
| `AddGenericContent` | `data/Piranha.Data.EF.SQLite/Migrations/20201106125402_AddGenericContent.cs` | 7-366 | 360 | 2 |
| `AddContentBlocks` | `data/Piranha.Data.EF.SQLite/Migrations/20210401091552_AddContentBlocks.Designer.cs` | 11-1855 | 1845 | 1 |
| `AddContentBlocks` | `data/Piranha.Data.EF.SQLite/Migrations/20210401091552_AddContentBlocks.cs` | 7-119 | 113 | 2 |
| `AddTranslationLastModified` | `data/Piranha.Data.EF.SQLite/Migrations/20210429141134_AddTranslationLastModified.Designer.cs` | 11-1858 | 1848 | 1 |
| `AddTranslationLastModified` | `data/Piranha.Data.EF.SQLite/Migrations/20210429141134_AddTranslationLastModified.cs` | 7-26 | 20 | 2 |
| `DbModelSnapshot` | `data/Piranha.Data.EF.SQLite/Migrations/DbModelSnapshot.cs` | 11-1858 | 1848 | 1 |
| `SQLiteDb` | `data/Piranha.Data.EF.SQLite/SQLiteDb.cs` | 16-26 | 11 | 1 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `DbFactory.SQLiteDb` | `data/Piranha.Data.EF.SQLite/DbFactory.cs` | 30-35 |
| `InitialCreate.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20171129204436_InitialCreate.Designer.cs` | 18-271 |
| `InitialCreate.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20171129204436_InitialCreate.cs` | 11-205 |
| `InitialCreate.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20171129204436_InitialCreate.cs` | 207-229 |
| `AddBlogging.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20171215130248_AddBlogging.Designer.cs` | 18-499 |
| `AddBlogging.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20171215130248_AddBlogging.cs` | 11-204 |
| `AddBlogging.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20171215130248_AddBlogging.cs` | 206-229 |
| `AddMediaVersions.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20180124170844_AddMediaVersions.Designer.cs` | 18-532 |
| `AddMediaVersions.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20180124170844_AddMediaVersions.cs` | 11-49 |
| `AddMediaVersions.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20180124170844_AddMediaVersions.cs` | 51-63 |
| `AddAliases.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20180203063923_AddAliases.Designer.cs` | 18-569 |
| `AddAliases.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20180203063923_AddAliases.cs` | 11-41 |
| `AddAliases.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20180203063923_AddAliases.cs` | 43-47 |
| `AddCLRContentType.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20180331212736_AddCLRContentType.Designer.cs` | 18-575 |
| `AddCLRContentType.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20180331212736_AddCLRContentType.cs` | 11-24 |
| `AddCLRContentType.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20180331212736_AddCLRContentType.cs` | 26-35 |
| `AddBlocks.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20180424093712_AddBlocks.Designer.cs` | 18-667 |
| `AddBlocks.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20180424093712_AddBlocks.cs` | 11-93 |
| `AddBlocks.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20180424093712_AddBlocks.cs` | 95-105 |
| `AddOriginalPageIdToPage.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20180430082044_AddOriginalPageIdToPage.Designer.cs` | 20-671 |
| `AddOriginalPageIdToPage.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20180430082044_AddOriginalPageIdToPage.cs` | 9-15 |
| `AddOriginalPageIdToPage.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20180430082044_AddOriginalPageIdToPage.cs` | 17-22 |
| `AddPostBlocks.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20180514215842_AddPostBlocks.Designer.cs` | 18-703 |
| `AddPostBlocks.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20180514215842_AddPostBlocks.cs` | 11-49 |
| `AddPostBlocks.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20180514215842_AddPostBlocks.cs` | 51-55 |
| `AddSiteContent.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20180529100047_AddSiteContent.Designer.cs` | 18-764 |
| `AddSiteContent.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20180529100047_AddSiteContent.cs` | 11-61 |
| `AddSiteContent.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20180529100047_AddSiteContent.cs` | 63-74 |
| `AddMediaVersionExtension.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20180531092411_AddMediaVersionExtension.Designer.cs` | 15-764 |
| `AddMediaVersionExtension.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20180531092411_AddMediaVersionExtension.cs` | 9-16 |
| `AddMediaVersionExtension.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20180531092411_AddMediaVersionExtension.cs` | 18-23 |
| `AddBlockParentId.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20180611095956_AddBlockParentId.Designer.cs` | 15-768 |
| `AddBlockParentId.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20180611095956_AddBlockParentId.cs` | 10-21 |
| `AddBlockParentId.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20180611095956_AddBlockParentId.cs` | 23-32 |
| `AddSiteContentLastModified.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20181016205919_AddSiteContentLastModified.Designer.cs` | 15-770 |
| `AddSiteContentLastModified.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20181016205919_AddSiteContentLastModified.cs` | 10-16 |
| `AddSiteContentLastModified.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20181016205919_AddSiteContentLastModified.cs` | 18-23 |
| `AddSiteCulture.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20181019125207_AddSiteCulture.Designer.cs` | 15-773 |
| `AddSiteCulture.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20181019125207_AddSiteCulture.cs` | 9-16 |
| `AddSiteCulture.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20181019125207_AddSiteCulture.cs` | 18-23 |
| `MoveBlockParentId.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20190516105914_MoveBlockParentId.Designer.cs` | 15-775 |
| `MoveBlockParentId.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20190516105914_MoveBlockParentId.cs` | 10-16 |
| `MoveBlockParentId.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20190516105914_MoveBlockParentId.cs` | 18-23 |
| `AddPageRevisions.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20190528064439_AddPageRevisions.Designer.cs` | 15-801 |
| `AddPageRevisions.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20190528064439_AddPageRevisions.cs` | 10-36 |
| `AddPageRevisions.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20190528064439_AddPageRevisions.cs` | 38-42 |
| `AddPostRevisions.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20190712055600_AddPostRevisions.Designer.cs` | 15-827 |
| `AddPostRevisions.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20190712055600_AddPostRevisions.cs` | 10-36 |
| `AddPostRevisions.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20190712055600_AddPostRevisions.cs` | 38-42 |
| `AddComments.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20200206085228_AddComments.Designer.cs` | 15-1186 |
| `AddComments.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20200206085228_AddComments.cs` | 10-160 |
| `AddComments.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20200206085228_AddComments.cs` | 162-211 |
| `AddPostInformation.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20200306083211_AddPostInformation.Designer.cs` | 15-1192 |
| `AddPostInformation.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20200306083211_AddPostInformation.cs` | 10-21 |
| `AddPostInformation.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20200306083211_AddPostInformation.cs` | 23-32 |
| `AddPageInformation.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20200517212349_AddPageInformation.Designer.cs` | 15-1198 |
| `AddPageInformation.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20200517212349_AddPageInformation.cs` | 10-21 |
| `AddPageInformation.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20200517212349_AddPageInformation.cs` | 23-32 |
| `AddSiteLogo.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20200619065706_AddSiteLogo.Designer.cs` | 15-1201 |
| `AddSiteLogo.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20200619065706_AddSiteLogo.cs` | 10-16 |
| `AddSiteLogo.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20200619065706_AddSiteLogo.cs` | 18-23 |
| `AddOgFields.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20200805065722_AddOgFields.Designer.cs` | 15-1231 |
| `AddOgFields.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20200805065722_AddOgFields.cs` | 10-59 |
| `AddOgFields.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20200805065722_AddOgFields.cs` | 61-94 |
| `AddGenericContent.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20201106125402_AddGenericContent.Designer.cs` | 15-1720 |
| `AddGenericContent.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20201106125402_AddGenericContent.cs` | 10-299 |
| `AddGenericContent.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20201106125402_AddGenericContent.cs` | 301-365 |
| `AddContentBlocks.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20210401091552_AddContentBlocks.Designer.cs` | 15-1854 |
| `AddContentBlocks.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20210401091552_AddContentBlocks.cs` | 10-102 |
| `AddContentBlocks.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20210401091552_AddContentBlocks.cs` | 104-118 |
| `AddTranslationLastModified.BuildTargetModel` | `data/Piranha.Data.EF.SQLite/Migrations/20210429141134_AddTranslationLastModified.Designer.cs` | 15-1857 |
| `AddTranslationLastModified.Up` | `data/Piranha.Data.EF.SQLite/Migrations/20210429141134_AddTranslationLastModified.cs` | 10-18 |
| `AddTranslationLastModified.Down` | `data/Piranha.Data.EF.SQLite/Migrations/20210429141134_AddTranslationLastModified.cs` | 20-25 |
| `DbModelSnapshot.BuildModel` | `data/Piranha.Data.EF.SQLite/Migrations/DbModelSnapshot.cs` | 15-1857 |
| `SQLiteDb.SQLiteDb` | `data/Piranha.Data.EF.SQLite/SQLiteDb.cs` | 23-25 |

## `examples/MvcWeb`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `CmsController` | `examples/MvcWeb/Controllers/CmsController.cs` | 9-128 | 120 | 5 |
| `SaveCommentModel` | `examples/MvcWeb/Models/SaveCommentModel.cs` | 3-10 | 8 | 0 |
| `StandardArchive` | `examples/MvcWeb/Models/StandardArchive.cs` | 6-13 | 8 | 0 |
| `StandardPage` | `examples/MvcWeb/Models/StandardPage.cs` | 6-9 | 4 | 0 |
| `StandardPost` | `examples/MvcWeb/Models/StandardPost.cs` | 6-14 | 9 | 0 |
| `Seed` | `examples/MvcWeb/Seed.cs` | 13-272 | 260 | 1 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `CmsController.CmsController` | `examples/MvcWeb/Controllers/CmsController.cs` | 19-23 |
| `CmsController.Archive` | `examples/MvcWeb/Controllers/CmsController.cs` | 35-50 |
| `CmsController.Page` | `examples/MvcWeb/Controllers/CmsController.cs` | 57-70 |
| `CmsController.Post` | `examples/MvcWeb/Controllers/CmsController.cs` | 77-94 |
| `CmsController.SavePostComment` | `examples/MvcWeb/Controllers/CmsController.cs` | 101-127 |
| `Seed.Task` | `examples/MvcWeb/Seed.cs` | 20-271 |

## `examples/RazorWeb`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `SetupController` | `examples/RazorWeb/Controllers/SetupController.cs` | 15-283 | 269 | 3 |
| `StandardArchive` | `examples/RazorWeb/Models/StandardArchive.cs` | 6-9 | 4 | 0 |
| `StandardPage` | `examples/RazorWeb/Models/StandardPage.cs` | 6-9 | 4 | 0 |
| `StandardPost` | `examples/RazorWeb/Models/StandardPost.cs` | 6-9 | 4 | 0 |
| `Seed` | `examples/RazorWeb/Seed.cs` | 13-272 | 260 | 1 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `SetupController.SetupController` | `examples/RazorWeb/Controllers/SetupController.cs` | 20-23 |
| `SetupController.IActionResult` | `examples/RazorWeb/Controllers/SetupController.cs` | 25-29 |
| `SetupController.Seed` | `examples/RazorWeb/Controllers/SetupController.cs` | 31-282 |
| `Seed.Task` | `examples/RazorWeb/Seed.cs` | 20-271 |

## `identity/Piranha.AspNetCore.Identity`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `RoleController` | `identity/Piranha.AspNetCore.Identity/Controllers/RoleController.cs` | 18-88 | 71 | 2 |
| `UserController` | `identity/Piranha.AspNetCore.Identity/Controllers/UserController.cs` | 26-237 | 212 | 7 |
| `Role` | `identity/Piranha.AspNetCore.Identity/Data/Role.cs` | 18-18 | 1 | 0 |
| `User` | `identity/Piranha.AspNetCore.Identity/Data/User.cs` | 18-18 | 1 | 0 |
| `Db` | `identity/Piranha.AspNetCore.Identity/Db.cs` | 18-122 | 105 | 3 |
| `DefaultIdentitySeed` | `identity/Piranha.AspNetCore.Identity/DefaultIdentitySeed.cs` | 19-63 | 45 | 2 |
| `IdentityModuleExtensions` | `identity/Piranha.AspNetCore.Identity/Extensions/IdentityModuleExtensions.cs` | 26-226 | 201 | 4 |
| `IdentityStartupExtensions` | `identity/Piranha.AspNetCore.Identity/Extensions/IdentityStartupExtensions.cs` | 18-93 | 76 | 2 |
| `IDb` | `identity/Piranha.AspNetCore.Identity/IDb.cs` | 17-64 | 48 | 2 |
| `IIdentitySeed` | `identity/Piranha.AspNetCore.Identity/IIdentitySeed.cs` | 16-22 | 7 | 1 |
| `IdentitySecurity` | `identity/Piranha.AspNetCore.Identity/IdentitySecurity.cs` | 18-81 | 64 | 3 |
| `RoleEditModel` | `identity/Piranha.AspNetCore.Identity/Models/RoleEditModel.cs` | 16-109 | 94 | 2 |
| `RoleListModel` | `identity/Piranha.AspNetCore.Identity/Models/RoleListModel.cs` | 13-52 | 40 | 1 |
| `RoleListModel.ListItem` | `identity/Piranha.AspNetCore.Identity/Models/RoleListModel.cs` | 45-51 | 7 | 0 |
| `UserEditModel` | `identity/Piranha.AspNetCore.Identity/Models/UserEditModel.cs` | 16-125 | 110 | 2 |
| `UserListModel` | `identity/Piranha.AspNetCore.Identity/Models/UserListModel.cs` | 13-61 | 49 | 1 |
| `UserListModel.ListItem` | `identity/Piranha.AspNetCore.Identity/Models/UserListModel.cs` | 52-60 | 9 | 0 |
| `Module` | `identity/Piranha.AspNetCore.Identity/Module.cs` | 20-95 | 76 | 1 |
| `Permissions` | `identity/Piranha.AspNetCore.Identity/Permissions.cs` | 16-45 | 30 | 1 |
| `Utils` | `identity/Piranha.AspNetCore.Identity/Utils.cs` | 16-39 | 24 | 1 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `RoleController.RoleController` | `identity/Piranha.AspNetCore.Identity/Controllers/RoleController.cs` | 24-27 |
| `RoleController.IActionResult` | `identity/Piranha.AspNetCore.Identity/Controllers/RoleController.cs` | 68-87 |
| `UserController.UserController` | `identity/Piranha.AspNetCore.Identity/Controllers/UserController.cs` | 40-45 |
| `UserController.UserListModel` | `identity/Piranha.AspNetCore.Identity/Controllers/UserController.cs` | 61-67 |
| `UserController.IActionResult` | `identity/Piranha.AspNetCore.Identity/Controllers/UserController.cs` | 73-79 |
| `UserController.UserEditModel` | `identity/Piranha.AspNetCore.Identity/Controllers/UserController.cs` | 96-102 |
| `UserController.Save` | `identity/Piranha.AspNetCore.Identity/Controllers/UserController.cs` | 108-188 |
| `UserController.Delete` | `identity/Piranha.AspNetCore.Identity/Controllers/UserController.cs` | 194-215 |
| `UserController.AsyncResult` | `identity/Piranha.AspNetCore.Identity/Controllers/UserController.cs` | 227-236 |
| `Db.Db` | `identity/Piranha.AspNetCore.Identity/Db.cs` | 43-64 |
| `Db.OnModelCreating` | `identity/Piranha.AspNetCore.Identity/Db.cs` | 70-81 |
| `Db.Seed` | `identity/Piranha.AspNetCore.Identity/Db.cs` | 86-121 |
| `DefaultIdentitySeed.DefaultIdentitySeed` | `identity/Piranha.AspNetCore.Identity/DefaultIdentitySeed.cs` | 36-40 |
| `DefaultIdentitySeed.Task` | `identity/Piranha.AspNetCore.Identity/DefaultIdentitySeed.cs` | 45-62 |
| `IdentityModuleExtensions.IServiceCollection` | `identity/Piranha.AspNetCore.Identity/Extensions/IdentityModuleExtensions.cs` | 160-167 |
| `IdentityModuleExtensions.SetDefaultOptions` | `identity/Piranha.AspNetCore.Identity/Extensions/IdentityModuleExtensions.cs` | 175-192 |
| `IdentityModuleExtensions.SetDefaultCookieOptions` | `identity/Piranha.AspNetCore.Identity/Extensions/IdentityModuleExtensions.cs` | 198-205 |
| `IdentityModuleExtensions.IApplicationBuilder` | `identity/Piranha.AspNetCore.Identity/Extensions/IdentityModuleExtensions.cs` | 212-225 |
| `IdentityStartupExtensions.PiranhaServiceBuilder` | `identity/Piranha.AspNetCore.Identity/Extensions/IdentityStartupExtensions.cs` | 70-80 |
| `IdentityStartupExtensions.PiranhaApplicationBuilder` | `identity/Piranha.AspNetCore.Identity/Extensions/IdentityStartupExtensions.cs` | 87-92 |
| `IDb.SaveChanges` | `identity/Piranha.AspNetCore.Identity/IDb.cs` | 58-58 |
| `IDb.SaveChangesAsync` | `identity/Piranha.AspNetCore.Identity/IDb.cs` | 63-63 |
| `IIdentitySeed.Task` | `identity/Piranha.AspNetCore.Identity/IIdentitySeed.cs` | 21-21 |
| `IdentitySecurity.IdentitySecurity` | `identity/Piranha.AspNetCore.Identity/IdentitySecurity.cs` | 38-43 |
| `IdentitySecurity.SignIn` | `identity/Piranha.AspNetCore.Identity/IdentitySecurity.cs` | 53-71 |
| `IdentitySecurity.Task` | `identity/Piranha.AspNetCore.Identity/IdentitySecurity.cs` | 77-80 |
| `RoleEditModel.RoleEditModel` | `identity/Piranha.AspNetCore.Identity/Models/RoleEditModel.cs` | 48-54 |
| `RoleEditModel.Save` | `identity/Piranha.AspNetCore.Identity/Models/RoleEditModel.cs` | 56-108 |
| `RoleListModel.RoleListModel` | `identity/Piranha.AspNetCore.Identity/Models/RoleListModel.cs` | 22-43 |
| `UserEditModel.UserEditModel` | `identity/Piranha.AspNetCore.Identity/Models/UserEditModel.cs` | 33-54 |
| `UserEditModel.Save` | `identity/Piranha.AspNetCore.Identity/Models/UserEditModel.cs` | 56-124 |
| `UserListModel.UserListModel` | `identity/Piranha.AspNetCore.Identity/Models/UserListModel.cs` | 17-50 |
| `Module.Init` | `identity/Piranha.AspNetCore.Identity/Module.cs` | 69-94 |
| `Permissions.All` | `identity/Piranha.AspNetCore.Identity/Permissions.cs` | 29-44 |
| `Utils.GetGravatarUrl` | `identity/Piranha.AspNetCore.Identity/Utils.cs` | 24-38 |

## `identity/Piranha.AspNetCore.Identity.MySQL`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `DbFactory` | `identity/Piranha.AspNetCore.Identity.MySQL/DbFactory.cs` | 22-38 | 17 | 1 |
| `IdentityMySQLDb` | `identity/Piranha.AspNetCore.Identity.MySQL/IdentityMySQLDb.cs` | 15-22 | 8 | 1 |
| `InitialCreate` | `identity/Piranha.AspNetCore.Identity.MySQL/Migrations/20180605110313_InitialCreate.Designer.cs` | 13-224 | 212 | 1 |
| `InitialCreate` | `identity/Piranha.AspNetCore.Identity.MySQL/Migrations/20180605110313_InitialCreate.cs` | 9-220 | 212 | 2 |
| `IdentityMySQLDbModelSnapshot` | `identity/Piranha.AspNetCore.Identity.MySQL/Migrations/IdentityMySQLDbModelSnapshot.cs` | 14-225 | 212 | 1 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `DbFactory.IdentityMySQLDb` | `identity/Piranha.AspNetCore.Identity.MySQL/DbFactory.cs` | 30-37 |
| `IdentityMySQLDb.IdentityMySQLDb` | `identity/Piranha.AspNetCore.Identity.MySQL/IdentityMySQLDb.cs` | 21-21 |
| `InitialCreate.BuildTargetModel` | `identity/Piranha.AspNetCore.Identity.MySQL/Migrations/20180605110313_InitialCreate.Designer.cs` | 17-223 |
| `InitialCreate.Up` | `identity/Piranha.AspNetCore.Identity.MySQL/Migrations/20180605110313_InitialCreate.cs` | 12-195 |
| `InitialCreate.Down` | `identity/Piranha.AspNetCore.Identity.MySQL/Migrations/20180605110313_InitialCreate.cs` | 197-219 |
| `IdentityMySQLDbModelSnapshot.BuildModel` | `identity/Piranha.AspNetCore.Identity.MySQL/Migrations/IdentityMySQLDbModelSnapshot.cs` | 18-224 |

## `identity/Piranha.AspNetCore.Identity.PostgreSQL`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `DbFactory` | `identity/Piranha.AspNetCore.Identity.PostgreSQL/DbFactory.cs` | 22-36 | 15 | 1 |
| `IdentityPostgreSQLDb` | `identity/Piranha.AspNetCore.Identity.PostgreSQL/IdentityPostgreSQLDb.cs` | 15-22 | 8 | 1 |
| `InitialCreate` | `identity/Piranha.AspNetCore.Identity.PostgreSQL/Migrations/20190513131618_InitialCreate.Designer.cs` | 14-223 | 210 | 1 |
| `InitialCreate` | `identity/Piranha.AspNetCore.Identity.PostgreSQL/Migrations/20190513131618_InitialCreate.cs` | 7-217 | 211 | 2 |
| `IdentityPostgreSQLDbModelSnapshot` | `identity/Piranha.AspNetCore.Identity.PostgreSQL/Migrations/IdentityPostgreSQLDbModelSnapshot.cs` | 15-226 | 212 | 1 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `DbFactory.IdentityPostgreSQLDb` | `identity/Piranha.AspNetCore.Identity.PostgreSQL/DbFactory.cs` | 30-35 |
| `IdentityPostgreSQLDb.IdentityPostgreSQLDb` | `identity/Piranha.AspNetCore.Identity.PostgreSQL/IdentityPostgreSQLDb.cs` | 21-21 |
| `InitialCreate.BuildTargetModel` | `identity/Piranha.AspNetCore.Identity.PostgreSQL/Migrations/20190513131618_InitialCreate.Designer.cs` | 18-222 |
| `InitialCreate.Up` | `identity/Piranha.AspNetCore.Identity.PostgreSQL/Migrations/20190513131618_InitialCreate.cs` | 9-192 |
| `InitialCreate.Down` | `identity/Piranha.AspNetCore.Identity.PostgreSQL/Migrations/20190513131618_InitialCreate.cs` | 194-216 |
| `IdentityPostgreSQLDbModelSnapshot.BuildModel` | `identity/Piranha.AspNetCore.Identity.PostgreSQL/Migrations/IdentityPostgreSQLDbModelSnapshot.cs` | 19-225 |

## `identity/Piranha.AspNetCore.Identity.SQLServer`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `DbFactory` | `identity/Piranha.AspNetCore.Identity.SQLServer/DbFactory.cs` | 22-36 | 15 | 1 |
| `IdentitySQLServerDb` | `identity/Piranha.AspNetCore.Identity.SQLServer/IdentitySQLServerDb.cs` | 15-22 | 8 | 1 |
| `InitialCreate` | `identity/Piranha.AspNetCore.Identity.SQLServer/Migrations/20180516203540_InitialCreate.Designer.cs` | 13-226 | 214 | 1 |
| `InitialCreate` | `identity/Piranha.AspNetCore.Identity.SQLServer/Migrations/20180516203540_InitialCreate.cs` | 9-222 | 214 | 2 |
| `IdentitySQLServerDbModelSnapshot` | `identity/Piranha.AspNetCore.Identity.SQLServer/Migrations/IdentitySQLServerDbModelSnapshot.cs` | 14-227 | 214 | 1 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `DbFactory.IdentitySQLServerDb` | `identity/Piranha.AspNetCore.Identity.SQLServer/DbFactory.cs` | 30-35 |
| `IdentitySQLServerDb.IdentitySQLServerDb` | `identity/Piranha.AspNetCore.Identity.SQLServer/IdentitySQLServerDb.cs` | 21-21 |
| `InitialCreate.BuildTargetModel` | `identity/Piranha.AspNetCore.Identity.SQLServer/Migrations/20180516203540_InitialCreate.Designer.cs` | 17-225 |
| `InitialCreate.Up` | `identity/Piranha.AspNetCore.Identity.SQLServer/Migrations/20180516203540_InitialCreate.cs` | 12-197 |
| `InitialCreate.Down` | `identity/Piranha.AspNetCore.Identity.SQLServer/Migrations/20180516203540_InitialCreate.cs` | 199-221 |
| `IdentitySQLServerDbModelSnapshot.BuildModel` | `identity/Piranha.AspNetCore.Identity.SQLServer/Migrations/IdentitySQLServerDbModelSnapshot.cs` | 18-226 |

## `identity/Piranha.AspNetCore.Identity.SQLite`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `DbFactory` | `identity/Piranha.AspNetCore.Identity.SQLite/DbFactory.cs` | 22-36 | 15 | 1 |
| `IdentitySQLiteDb` | `identity/Piranha.AspNetCore.Identity.SQLite/IdentitySQLiteDb.cs` | 15-22 | 8 | 1 |
| `InitialCreate` | `identity/Piranha.AspNetCore.Identity.SQLite/Migrations/20180516194744_InitialCreate.Designer.cs` | 13-223 | 211 | 1 |
| `InitialCreate` | `identity/Piranha.AspNetCore.Identity.SQLite/Migrations/20180516194744_InitialCreate.cs` | 8-219 | 212 | 2 |
| `IdentitySQLiteDbModelSnapshot` | `identity/Piranha.AspNetCore.Identity.SQLite/Migrations/IdentitySQLiteDbModelSnapshot.cs` | 14-224 | 211 | 1 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `DbFactory.IdentitySQLiteDb` | `identity/Piranha.AspNetCore.Identity.SQLite/DbFactory.cs` | 30-35 |
| `IdentitySQLiteDb.IdentitySQLiteDb` | `identity/Piranha.AspNetCore.Identity.SQLite/IdentitySQLiteDb.cs` | 21-21 |
| `InitialCreate.BuildTargetModel` | `identity/Piranha.AspNetCore.Identity.SQLite/Migrations/20180516194744_InitialCreate.Designer.cs` | 17-222 |
| `InitialCreate.Up` | `identity/Piranha.AspNetCore.Identity.SQLite/Migrations/20180516194744_InitialCreate.cs` | 11-194 |
| `InitialCreate.Down` | `identity/Piranha.AspNetCore.Identity.SQLite/Migrations/20180516194744_InitialCreate.cs` | 196-218 |
| `IdentitySQLiteDbModelSnapshot.BuildModel` | `identity/Piranha.AspNetCore.Identity.SQLite/Migrations/IdentitySQLiteDbModelSnapshot.cs` | 18-223 |

## `test/Piranha.AspNetCore.Identity.Tests`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `UserListModelTests` | `test/Piranha.AspNetCore.Identity.Tests/UserListModelTests.cs` | 11-59 | 49 | 1 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `UserListModelTests.Get_ReturnsUsersWithTheirRoles` | `test/Piranha.AspNetCore.Identity.Tests/UserListModelTests.cs` | 13-58 |

## `test/Piranha.Manager.Tests`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `ManagerScriptingTests` | `test/Piranha.Manager.Tests/ManagerScriptingTests.cs` | 16-58 | 43 | 2 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `ManagerScriptingTests.CustomScriptListTest` | `test/Piranha.Manager.Tests/ManagerScriptingTests.cs` | 23-52 |
| `ManagerScriptingTests.ManagerScriptingTests` | `test/Piranha.Manager.Tests/ManagerScriptingTests.cs` | 54-57 |

## `test/Piranha.Tests`

### Classes / interfaces / enums

| Qualified name | File | Lines | line_count | method_count |
|---|---|---|---|---|
| `App` | `test/Piranha.Tests/App.cs` | 17-108 | 92 | 10 |
| `TypeBuilderTests` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 18-590 | 573 | 1 |
| `TypeBuilderTests.MyContent` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 21-26 | 6 | 0 |
| `TypeBuilderTests.SimpleContentType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 28-31 | 4 | 0 |
| `TypeBuilderTests.CategorizedContentType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 33-37 | 5 | 0 |
| `TypeBuilderTests.TaggedContentType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 39-43 | 5 | 0 |
| `TypeBuilderTests.ComplexContentType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 45-64 | 20 | 0 |
| `ComplexContentType.BodyRegion` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 51-57 | 7 | 0 |
| `TypeBuilderTests.SimplePageType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 66-71 | 6 | 0 |
| `TypeBuilderTests.RoutedPageType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 73-77 | 5 | 0 |
| `TypeBuilderTests.ArchivePageType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 79-83 | 5 | 0 |
| `TypeBuilderTests.ComplexPageType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 85-105 | 21 | 0 |
| `ComplexPageType.BodyRegion` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 92-98 | 7 | 0 |
| `TypeBuilderTests.SimplePostType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 107-112 | 6 | 0 |
| `TypeBuilderTests.RoutedPostType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 114-118 | 5 | 0 |
| `TypeBuilderTests.ComplexPostType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 120-140 | 21 | 0 |
| `ComplexPostType.BodyRegion` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 127-133 | 7 | 0 |
| `TypeBuilderTests.SimpleSiteType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 142-147 | 6 | 0 |
| `TypeBuilderTests.ComplexSiteType` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 149-165 | 17 | 0 |
| `ComplexSiteType.BodyRegion` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 152-158 | 7 | 0 |
| `BaseTests` | `test/Piranha.Tests/BaseTests.cs` | 20-61 | 42 | 5 |
| `BaseTestsAsync` | `test/Piranha.Tests/BaseTestsAsync.cs` | 24-87 | 64 | 4 |
| `Blocks` | `test/Piranha.Tests/Blocks.cs` | 18-511 | 494 | 25 |
| `Config` | `test/Piranha.Tests/Config.cs` | 15-162 | 148 | 10 |
| `DataModelMapperTests` | `test/Piranha.Tests/DataModelMapperTests.cs` | 17-191 | 175 | 5 |
| `DataModelMapperTests.TestPage` | `test/Piranha.Tests/DataModelMapperTests.cs` | 19-19 | 1 | 0 |
| `DataModelMapperTests.TestPost` | `test/Piranha.Tests/DataModelMapperTests.cs` | 21-21 | 1 | 0 |
| `DataModelMapperTests.TestSiteContent` | `test/Piranha.Tests/DataModelMapperTests.cs` | 23-23 | 1 | 0 |
| `Fields` | `test/Piranha.Tests/Fields.cs` | 21-972 | 952 | 73 |
| `Fields.MyFirstField` | `test/Piranha.Tests/Fields.cs` | 23-24 | 2 | 0 |
| `Fields.MySecondField` | `test/Piranha.Tests/Fields.cs` | 26-27 | 2 | 0 |
| `Fields.MyThirdField` | `test/Piranha.Tests/Fields.cs` | 29-30 | 2 | 0 |
| `Fields.MyEnum` | `test/Piranha.Tests/Fields.cs` | 34-37 | 4 | 0 |
| `AliasHookTests` | `test/Piranha.Tests/Hooks/AliasHookTests.cs` | 16-148 | 133 | 1 |
| `AliasHookTests.AliasOnLoadException` | `test/Piranha.Tests/Hooks/AliasHookTests.cs` | 23-23 | 1 | 0 |
| `AliasHookTests.AliasOnBeforeSaveException` | `test/Piranha.Tests/Hooks/AliasHookTests.cs` | 24-24 | 1 | 0 |
| `AliasHookTests.AliasOnAfterSaveException` | `test/Piranha.Tests/Hooks/AliasHookTests.cs` | 25-25 | 1 | 0 |
| `AliasHookTests.AliasOnBeforeDeleteException` | `test/Piranha.Tests/Hooks/AliasHookTests.cs` | 26-26 | 1 | 0 |
| `AliasHookTests.AliasOnAfterDeleteException` | `test/Piranha.Tests/Hooks/AliasHookTests.cs` | 27-27 | 1 | 0 |
| `ParamHookTests` | `test/Piranha.Tests/Hooks/ParamHookTests.cs` | 16-131 | 116 | 1 |
| `ParamHookTests.ParamOnLoadException` | `test/Piranha.Tests/Hooks/ParamHookTests.cs` | 22-22 | 1 | 0 |
| `ParamHookTests.ParamOnBeforeSaveException` | `test/Piranha.Tests/Hooks/ParamHookTests.cs` | 23-23 | 1 | 0 |
| `ParamHookTests.ParamOnAfterSaveException` | `test/Piranha.Tests/Hooks/ParamHookTests.cs` | 24-24 | 1 | 0 |
| `ParamHookTests.ParamOnBeforeDeleteException` | `test/Piranha.Tests/Hooks/ParamHookTests.cs` | 25-25 | 1 | 0 |
| `ParamHookTests.ParamOnAfterDeleteException` | `test/Piranha.Tests/Hooks/ParamHookTests.cs` | 26-26 | 1 | 0 |
| `SiteHookTests` | `test/Piranha.Tests/Hooks/SiteHookTests.cs` | 16-131 | 116 | 1 |
| `SiteHookTests.SiteOnLoadException` | `test/Piranha.Tests/Hooks/SiteHookTests.cs` | 22-22 | 1 | 0 |
| `SiteHookTests.SiteOnBeforeSaveException` | `test/Piranha.Tests/Hooks/SiteHookTests.cs` | 23-23 | 1 | 0 |
| `SiteHookTests.SiteOnAfterSaveException` | `test/Piranha.Tests/Hooks/SiteHookTests.cs` | 24-24 | 1 | 0 |
| `SiteHookTests.SiteOnBeforeDeleteException` | `test/Piranha.Tests/Hooks/SiteHookTests.cs` | 25-25 | 1 | 0 |
| `SiteHookTests.SiteOnAfterDeleteException` | `test/Piranha.Tests/Hooks/SiteHookTests.cs` | 26-26 | 1 | 0 |
| `MediaServiceTests` | `test/Piranha.Tests/ImageSharp/MediaServiceTests.cs` | 15-105 | 91 | 1 |
| `ProcessorTests` | `test/Piranha.Tests/ImageSharp/ProcessorTests.cs` | 16-99 | 84 | 5 |
| `MediaMgr` | `test/Piranha.Tests/MediaMgr.cs` | 16-80 | 65 | 8 |
| `MemCache` | `test/Piranha.Tests/MemCache.cs` | 16-74 | 59 | 1 |
| `Permissions` | `test/Piranha.Tests/Permissions.cs` | 15-72 | 58 | 6 |
| `Searchable` | `test/Piranha.Tests/Searchable.cs` | 19-146 | 128 | 8 |
| `Serializers` | `test/Piranha.Tests/Serializers.cs` | 18-539 | 522 | 48 |
| `Serializers.ColorType` | `test/Piranha.Tests/Serializers.cs` | 20-25 | 6 | 0 |
| `AliasTestsMemoryCache` | `test/Piranha.Tests/Services/AliasTests.cs` | 18-26 | 9 | 1 |
| `AliasTestsDistributedCache` | `test/Piranha.Tests/Services/AliasTests.cs` | 28-36 | 9 | 1 |
| `AliasTests` | `test/Piranha.Tests/Services/AliasTests.cs` | 38-363 | 326 | 2 |
| `CommentTestsMemoryCache` | `test/Piranha.Tests/Services/CommentTests.cs` | 20-28 | 9 | 1 |
| `CommentTestsDistributedCache` | `test/Piranha.Tests/Services/CommentTests.cs` | 30-38 | 9 | 1 |
| `CommentTests` | `test/Piranha.Tests/Services/CommentTests.cs` | 40-411 | 372 | 2 |
| `CommentTests.BlogArchive` | `test/Piranha.Tests/Services/CommentTests.cs` | 49-50 | 2 | 0 |
| `CommentTests.BlogPost` | `test/Piranha.Tests/Services/CommentTests.cs` | 52-53 | 2 | 0 |
| `ContentTestsMemoryCache` | `test/Piranha.Tests/Services/ContentTests.cs` | 21-29 | 9 | 1 |
| `ContentTestsDistributedCache` | `test/Piranha.Tests/Services/ContentTests.cs` | 31-39 | 9 | 1 |
| `ContentTests` | `test/Piranha.Tests/Services/ContentTests.cs` | 41-212 | 172 | 1 |
| `ContentTests.MyContentGroup` | `test/Piranha.Tests/Services/ContentTests.cs` | 50-53 | 4 | 0 |
| `ContentTests.MyContent` | `test/Piranha.Tests/Services/ContentTests.cs` | 55-60 | 6 | 0 |
| `MediaTestsMemoryCache` | `test/Piranha.Tests/Services/MediaTests.cs` | 18-26 | 9 | 1 |
| `MediaTestsDistributedCache` | `test/Piranha.Tests/Services/MediaTests.cs` | 28-36 | 9 | 1 |
| `MediaTests` | `test/Piranha.Tests/Services/MediaTests.cs` | 38-348 | 311 | 2 |
| `PageTestsMemoryCache` | `test/Piranha.Tests/Services/PageTests.cs` | 23-31 | 9 | 1 |
| `PageTestsDistributedCache` | `test/Piranha.Tests/Services/PageTests.cs` | 33-41 | 9 | 1 |
| `PageTests` | `test/Piranha.Tests/Services/PageTests.cs` | 43-1141 | 1099 | 2 |
| `PageTests.IMyService` | `test/Piranha.Tests/Services/PageTests.cs` | 55-58 | 4 | 0 |
| `PageTests.MyService` | `test/Piranha.Tests/Services/PageTests.cs` | 60-63 | 4 | 0 |
| `PageTests.MyFourthField` | `test/Piranha.Tests/Services/PageTests.cs` | 65-72 | 8 | 1 |
| `PageTests.ComplexRegion` | `test/Piranha.Tests/Services/PageTests.cs` | 74-80 | 7 | 0 |
| `PageTests.MyPage` | `test/Piranha.Tests/Services/PageTests.cs` | 82-89 | 8 | 0 |
| `PageTests.MyBlogPage` | `test/Piranha.Tests/Services/PageTests.cs` | 91-98 | 8 | 0 |
| `PageTests.MissingPage` | `test/Piranha.Tests/Services/PageTests.cs` | 100-107 | 8 | 0 |
| `PageTests.MyCollectionPage` | `test/Piranha.Tests/Services/PageTests.cs` | 109-116 | 8 | 0 |
| `PageTests.MyDIPage` | `test/Piranha.Tests/Services/PageTests.cs` | 118-123 | 6 | 0 |
| `PageTypeTestsMemoryCache` | `test/Piranha.Tests/Services/PageTypeTests.cs` | 18-26 | 9 | 1 |
| `PageTypeTestsDistributedCache` | `test/Piranha.Tests/Services/PageTypeTests.cs` | 28-36 | 9 | 1 |
| `PageTypeTests` | `test/Piranha.Tests/Services/PageTypeTests.cs` | 38-258 | 221 | 2 |
| `ParamTestsMemoryCache` | `test/Piranha.Tests/Services/ParamTests.cs` | 19-27 | 9 | 1 |
| `ParamTestsDistributedCache` | `test/Piranha.Tests/Services/ParamTests.cs` | 29-37 | 9 | 1 |
| `ParamTests` | `test/Piranha.Tests/Services/ParamTests.cs` | 39-247 | 209 | 2 |
| `PostTestsMemoryCache` | `test/Piranha.Tests/Services/PostTests.cs` | 23-31 | 9 | 1 |
| `PostTestsDistributedCache` | `test/Piranha.Tests/Services/PostTests.cs` | 33-41 | 9 | 1 |
| `PostTests` | `test/Piranha.Tests/Services/PostTests.cs` | 43-825 | 783 | 2 |
| `PostTests.IMyService` | `test/Piranha.Tests/Services/PostTests.cs` | 54-57 | 4 | 0 |
| `PostTests.MyService` | `test/Piranha.Tests/Services/PostTests.cs` | 59-62 | 4 | 0 |
| `PostTests.MyFourthField` | `test/Piranha.Tests/Services/PostTests.cs` | 64-71 | 8 | 1 |
| `PostTests.BlogPage` | `test/Piranha.Tests/Services/PostTests.cs` | 73-74 | 2 | 0 |
| `PostTests.MyPost` | `test/Piranha.Tests/Services/PostTests.cs` | 76-83 | 8 | 0 |
| `PostTests.MissingPost` | `test/Piranha.Tests/Services/PostTests.cs` | 85-92 | 8 | 0 |
| `PostTests.MyCollectionPost` | `test/Piranha.Tests/Services/PostTests.cs` | 94-99 | 6 | 0 |
| `PostTests.MyDIPost` | `test/Piranha.Tests/Services/PostTests.cs` | 101-106 | 6 | 0 |
| `PostTypeTestsMemoryCache` | `test/Piranha.Tests/Services/PostTypeTests.cs` | 18-26 | 9 | 1 |
| `PostTypeTestsDistributedCache` | `test/Piranha.Tests/Services/PostTypeTests.cs` | 28-36 | 9 | 1 |
| `PostTypeTests` | `test/Piranha.Tests/Services/PostTypeTests.cs` | 38-258 | 221 | 2 |
| `SiteTestsMemoryCache` | `test/Piranha.Tests/Services/SiteTests.cs` | 22-30 | 9 | 1 |
| `SiteTestsDistributedCache` | `test/Piranha.Tests/Services/SiteTests.cs` | 32-40 | 9 | 1 |
| `SiteTests` | `test/Piranha.Tests/Services/SiteTests.cs` | 42-616 | 575 | 2 |
| `SiteTests.MyPage` | `test/Piranha.Tests/Services/SiteTests.cs` | 54-59 | 6 | 0 |
| `SiteTests.MySiteContent` | `test/Piranha.Tests/Services/SiteTests.cs` | 61-69 | 9 | 0 |
| `SiteTypeTestsMemoryCache` | `test/Piranha.Tests/Services/SiteTypeTests.cs` | 18-26 | 9 | 1 |
| `SiteTypeTestsDistributedCache` | `test/Piranha.Tests/Services/SiteTypeTests.cs` | 28-36 | 9 | 1 |
| `SiteTypeTests` | `test/Piranha.Tests/Services/SiteTypeTests.cs` | 38-257 | 220 | 2 |
| `Sitemaps` | `test/Piranha.Tests/Sitemaps.cs` | 16-103 | 88 | 10 |
| `Taxonomies` | `test/Piranha.Tests/Taxonomies.cs` | 15-26 | 12 | 1 |
| `DeepClone` | `test/Piranha.Tests/Utils/DeepClone.cs` | 16-56 | 41 | 3 |
| `ETag` | `test/Piranha.Tests/Utils/ETag.cs` | 15-48 | 34 | 3 |
| `FormatBytes` | `test/Piranha.Tests/Utils/FormatBytes.cs` | 16-51 | 36 | 5 |
| `InternalId` | `test/Piranha.Tests/Utils/InternalId.cs` | 15-22 | 8 | 1 |
| `Slug` | `test/Piranha.Tests/Utils/Slug.cs` | 15-556 | 542 | 17 |
| `Subset` | `test/Piranha.Tests/Utils/Subset.cs` | 15-46 | 32 | 3 |
| `UI` | `test/Piranha.Tests/Utils/UI.cs` | 17-102 | 86 | 9 |

### Functions / methods

| Qualified name | File | Lines |
|---|---|---|
| `App.Init` | `test/Piranha.Tests/App.cs` | 22-27 |
| `App.Cleanup` | `test/Piranha.Tests/App.cs` | 33-33 |
| `App.AppInit` | `test/Piranha.Tests/App.cs` | 35-41 |
| `App.Markdown` | `test/Piranha.Tests/App.cs` | 43-53 |
| `App.MarkdownEmptyString` | `test/Piranha.Tests/App.cs` | 55-58 |
| `App.MarkdownNullString` | `test/Piranha.Tests/App.cs` | 60-63 |
| `App.Fields` | `test/Piranha.Tests/App.cs` | 65-69 |
| `App.Modules` | `test/Piranha.Tests/App.cs` | 71-74 |
| `App.PropertyBindings` | `test/Piranha.Tests/App.cs` | 76-81 |
| `App.IApi` | `test/Piranha.Tests/App.cs` | 83-107 |
| `TypeBuilderTests.Task` | `test/Piranha.Tests/AttributeBuilder/TypeBuilderTests.cs` | 565-589 |
| `BaseTests.BaseTests` | `test/Piranha.Tests/BaseTests.cs` | 29-31 |
| `BaseTests.Dispose` | `test/Piranha.Tests/BaseTests.cs` | 36-38 |
| `BaseTests.Init` | `test/Piranha.Tests/BaseTests.cs` | 43-43 |
| `BaseTests.Cleanup` | `test/Piranha.Tests/BaseTests.cs` | 49-49 |
| `BaseTests.IDb` | `test/Piranha.Tests/BaseTests.cs` | 54-60 |
| `BaseTestsAsync.Task` | `test/Piranha.Tests/BaseTestsAsync.cs` | 32-32 |
| `BaseTestsAsync.IServiceCollection` | `test/Piranha.Tests/BaseTestsAsync.cs` | 34-43 |
| `BaseTestsAsync.IDb` | `test/Piranha.Tests/BaseTestsAsync.cs` | 48-54 |
| `BaseTestsAsync.IApi` | `test/Piranha.Tests/BaseTestsAsync.cs` | 59-86 |
| `Blocks.AudioBlockNoTitle` | `test/Piranha.Tests/Blocks.cs` | 66-73 |
| `Blocks.ImageBlockNoTitle` | `test/Piranha.Tests/Blocks.cs` | 97-104 |
| `Blocks.Task` | `test/Piranha.Tests/Blocks.cs` | 106-126 |
| `Blocks.HtmlBlockNoTitle` | `test/Piranha.Tests/Blocks.cs` | 128-135 |
| `Blocks.HtmlBlockHasTitle` | `test/Piranha.Tests/Blocks.cs` | 137-150 |
| `Blocks.HtmlBlockHasLongTitle` | `test/Piranha.Tests/Blocks.cs` | 152-166 |
| `Blocks.PageBlockNoTitle` | `test/Piranha.Tests/Blocks.cs` | 168-175 |
| `Blocks.PageBlockHasTitle` | `test/Piranha.Tests/Blocks.cs` | 177-195 |
| `Blocks.PostBlockNoTitle` | `test/Piranha.Tests/Blocks.cs` | 197-204 |
| `Blocks.PostBlockHasTitle` | `test/Piranha.Tests/Blocks.cs` | 206-224 |
| `Blocks.QuoteBlockNoTitle` | `test/Piranha.Tests/Blocks.cs` | 226-233 |
| `Blocks.QuoteBlockHasTitle` | `test/Piranha.Tests/Blocks.cs` | 235-248 |
| `Blocks.SeparatorBlockTitle` | `test/Piranha.Tests/Blocks.cs` | 250-257 |
| `Blocks.TextBlockNoTitle` | `test/Piranha.Tests/Blocks.cs` | 259-266 |
| `Blocks.TextBlockHasTitle` | `test/Piranha.Tests/Blocks.cs` | 268-281 |
| `Blocks.VideoBlockNoTitle` | `test/Piranha.Tests/Blocks.cs` | 283-290 |
| `Blocks.VideoBlockHasTitle` | `test/Piranha.Tests/Blocks.cs` | 292-308 |
| `Blocks.DeserializeHtmlBlock` | `test/Piranha.Tests/Blocks.cs` | 310-336 |
| `Blocks.SerializeHtmlBlock` | `test/Piranha.Tests/Blocks.cs` | 338-357 |
| `Blocks.DeserializeImageBlock` | `test/Piranha.Tests/Blocks.cs` | 359-385 |
| `Blocks.SerializeImageBlock` | `test/Piranha.Tests/Blocks.cs` | 387-406 |
| `Blocks.DeserializeTextBlock` | `test/Piranha.Tests/Blocks.cs` | 408-434 |
| `Blocks.SerializeTextBlock` | `test/Piranha.Tests/Blocks.cs` | 436-455 |
| `Blocks.DeserializeQuoteBlock` | `test/Piranha.Tests/Blocks.cs` | 457-483 |
| `Blocks.SerializeQuoteBlock` | `test/Piranha.Tests/Blocks.cs` | 485-510 |
| `Config.Task` | `test/Piranha.Tests/Config.cs` | 45-48 |
| `Config.ArchivePageSize` | `test/Piranha.Tests/Config.cs` | 50-61 |
| `Config.CacheExpiresPages` | `test/Piranha.Tests/Config.cs` | 63-74 |
| `Config.CacheExpiresPosts` | `test/Piranha.Tests/Config.cs` | 76-87 |
| `Config.CommentsApprove` | `test/Piranha.Tests/Config.cs` | 89-100 |
| `Config.CommentsPageSize` | `test/Piranha.Tests/Config.cs` | 102-113 |
| `Config.HierarchicalPageSlugs` | `test/Piranha.Tests/Config.cs` | 115-126 |
| `Config.ManagerExpandedSitemapLevels` | `test/Piranha.Tests/Config.cs` | 128-139 |
| `Config.MediaCDN` | `test/Piranha.Tests/Config.cs` | 141-150 |
| `Config.MediaCDNTrailingSlash` | `test/Piranha.Tests/Config.cs` | 152-161 |
| `DataModelMapperTests.MapsPageDataToModel` | `test/Piranha.Tests/DataModelMapperTests.cs` | 25-58 |
| `DataModelMapperTests.MapsPageModelToDataWithoutOverwritingManagedCollections` | `test/Piranha.Tests/DataModelMapperTests.cs` | 60-97 |
| `DataModelMapperTests.MapsPostTaxonomies` | `test/Piranha.Tests/DataModelMapperTests.cs` | 99-140 |
| `DataModelMapperTests.MapsSitemapPermissions` | `test/Piranha.Tests/DataModelMapperTests.cs` | 142-161 |
| `DataModelMapperTests.MapsSiteModelToDataWithoutOverwritingSiteSettings` | `test/Piranha.Tests/DataModelMapperTests.cs` | 163-190 |
| `Fields.Init` | `test/Piranha.Tests/Fields.cs` | 42-51 |
| `Fields.Cleanup` | `test/Piranha.Tests/Fields.cs` | 57-57 |
| `Fields.RegisterSelect` | `test/Piranha.Tests/Fields.cs` | 59-64 |
| `Fields.GetByType` | `test/Piranha.Tests/Fields.cs` | 66-72 |
| `Fields.GetByTypeLocal` | `test/Piranha.Tests/Fields.cs` | 74-80 |
| `Fields.GetByTypeName` | `test/Piranha.Tests/Fields.cs` | 82-88 |
| `Fields.GetByTypeNameLocal` | `test/Piranha.Tests/Fields.cs` | 90-96 |
| `Fields.GetByShorthand` | `test/Piranha.Tests/Fields.cs` | 98-104 |
| `Fields.GetByShorthandLocal` | `test/Piranha.Tests/Fields.cs` | 106-112 |
| `Fields.Register` | `test/Piranha.Tests/Fields.cs` | 114-121 |
| `Fields.RegisterLocal` | `test/Piranha.Tests/Fields.cs` | 123-130 |
| `Fields.UnRegister` | `test/Piranha.Tests/Fields.cs` | 132-139 |
| `Fields.UnRegisterLocal` | `test/Piranha.Tests/Fields.cs` | 141-148 |
| `Fields.Enumerate` | `test/Piranha.Tests/Fields.cs` | 150-155 |
| `Fields.EnumerateLocal` | `test/Piranha.Tests/Fields.cs` | 157-162 |
| `Fields.CheckBoxFieldConversions` | `test/Piranha.Tests/Fields.cs` | 164-172 |
| `Fields.CheckBoxFieldEquals` | `test/Piranha.Tests/Fields.cs` | 174-186 |
| `Fields.CheckBoxFieldNotEquals` | `test/Piranha.Tests/Fields.cs` | 188-200 |
| `Fields.ColorFieldConversions` | `test/Piranha.Tests/Fields.cs` | 202-212 |
| `Fields.ColorFieldEquals` | `test/Piranha.Tests/Fields.cs` | 214-229 |
| `Fields.ColorFieldNotEquals` | `test/Piranha.Tests/Fields.cs` | 231-246 |
| `Fields.DateFieldConversions` | `test/Piranha.Tests/Fields.cs` | 248-254 |
| `Fields.DateFieldEquals` | `test/Piranha.Tests/Fields.cs` | 256-268 |
| `Fields.DateFieldNotEquals` | `test/Piranha.Tests/Fields.cs` | 270-282 |
| `Fields.HtmlFieldConversions` | `test/Piranha.Tests/Fields.cs` | 284-293 |
| `Fields.HtmlFieldEquals` | `test/Piranha.Tests/Fields.cs` | 295-307 |
| `Fields.HtmlFieldNotEquals` | `test/Piranha.Tests/Fields.cs` | 309-321 |
| `Fields.HtmlFieldTitle` | `test/Piranha.Tests/Fields.cs` | 323-328 |
| `Fields.HtmlFieldTitleMaxLength` | `test/Piranha.Tests/Fields.cs` | 330-339 |
| `Fields.ImageFieldConversions` | `test/Piranha.Tests/Fields.cs` | 341-350 |
| `Fields.ImageFieldEquals` | `test/Piranha.Tests/Fields.cs` | 365-377 |
| `Fields.ImageFieldNotEquals` | `test/Piranha.Tests/Fields.cs` | 379-391 |
| `Fields.DocumentFieldConversions` | `test/Piranha.Tests/Fields.cs` | 393-402 |
| `Fields.DocumentFieldEquals` | `test/Piranha.Tests/Fields.cs` | 417-429 |
| `Fields.DocumentFieldNotEquals` | `test/Piranha.Tests/Fields.cs` | 431-443 |
| `Fields.VideoFieldConversions` | `test/Piranha.Tests/Fields.cs` | 445-454 |
| `Fields.VideoFieldEquals` | `test/Piranha.Tests/Fields.cs` | 469-481 |
| `Fields.VideoFieldNotEquals` | `test/Piranha.Tests/Fields.cs` | 483-495 |
| `Fields.AudioFieldConversions` | `test/Piranha.Tests/Fields.cs` | 497-507 |
| `Fields.AudioFieldEquals` | `test/Piranha.Tests/Fields.cs` | 525-540 |
| `Fields.AudioFieldNotEquals` | `test/Piranha.Tests/Fields.cs` | 542-557 |
| `Fields.MediaFieldConversions` | `test/Piranha.Tests/Fields.cs` | 559-568 |
| `Fields.Task` | `test/Piranha.Tests/Fields.cs` | 570-581 |
| `Fields.MediaFieldEquals` | `test/Piranha.Tests/Fields.cs` | 583-595 |
| `Fields.MediaFieldNotEquals` | `test/Piranha.Tests/Fields.cs` | 597-609 |
| `Fields.ImageFieldConversionsNullImage` | `test/Piranha.Tests/Fields.cs` | 611-620 |
| `Fields.DocumentFieldConversionsNullDocument` | `test/Piranha.Tests/Fields.cs` | 622-631 |
| `Fields.VideoFieldConversionsNullVideo` | `test/Piranha.Tests/Fields.cs` | 633-642 |
| `Fields.AudioFieldConversionsNullAudio` | `test/Piranha.Tests/Fields.cs` | 644-654 |
| `Fields.MediaFieldConversionsNullMedia` | `test/Piranha.Tests/Fields.cs` | 656-665 |
| `Fields.MarkdownFieldConversions` | `test/Piranha.Tests/Fields.cs` | 667-677 |
| `Fields.MarkdownFieldEquals` | `test/Piranha.Tests/Fields.cs` | 679-691 |
| `Fields.MarkdownFieldNotEquals` | `test/Piranha.Tests/Fields.cs` | 693-705 |
| `Fields.NumberFieldConversions` | `test/Piranha.Tests/Fields.cs` | 707-717 |
| `Fields.NumberFieldEquals` | `test/Piranha.Tests/Fields.cs` | 719-731 |
| `Fields.NumberFieldNotEquals` | `test/Piranha.Tests/Fields.cs` | 733-745 |
| `Fields.PageFieldEquals` | `test/Piranha.Tests/Fields.cs` | 747-759 |
| `Fields.PageFieldNotEquals` | `test/Piranha.Tests/Fields.cs` | 761-773 |
| `Fields.PostFieldEquals` | `test/Piranha.Tests/Fields.cs` | 775-787 |
| `Fields.PostFieldNotEquals` | `test/Piranha.Tests/Fields.cs` | 789-801 |
| `Fields.SelectFieldEquals` | `test/Piranha.Tests/Fields.cs` | 803-815 |
| `Fields.SelectFieldNotEquals` | `test/Piranha.Tests/Fields.cs` | 817-829 |
| `Fields.StringFieldConversions` | `test/Piranha.Tests/Fields.cs` | 831-840 |
| `Fields.StringFieldEquals` | `test/Piranha.Tests/Fields.cs` | 842-854 |
| `Fields.StringFieldNotEquals` | `test/Piranha.Tests/Fields.cs` | 856-868 |
| `Fields.TextFieldConversions` | `test/Piranha.Tests/Fields.cs` | 870-879 |
| `Fields.TextFieldEquals` | `test/Piranha.Tests/Fields.cs` | 881-893 |
| `Fields.TextFieldNotEquals` | `test/Piranha.Tests/Fields.cs` | 895-907 |
| `Fields.GetFieldTitleNull` | `test/Piranha.Tests/Fields.cs` | 909-914 |
| `Fields.GetFieldTitle` | `test/Piranha.Tests/Fields.cs` | 916-921 |
| `Fields.GetFieldTitleMaxLength` | `test/Piranha.Tests/Fields.cs` | 923-933 |
| `Fields.ReadonlyFieldConversions` | `test/Piranha.Tests/Fields.cs` | 935-945 |
| `Fields.IApi` | `test/Piranha.Tests/Fields.cs` | 947-971 |
| `AliasHookTests.Task` | `test/Piranha.Tests/Hooks/AliasHookTests.cs` | 135-147 |
| `ParamHookTests.Task` | `test/Piranha.Tests/Hooks/ParamHookTests.cs` | 118-130 |
| `SiteHookTests.Task` | `test/Piranha.Tests/Hooks/SiteHookTests.cs` | 118-130 |
| `MediaServiceTests.Task` | `test/Piranha.Tests/ImageSharp/MediaServiceTests.cs` | 94-104 |
| `ProcessorTests.GetSizeStream` | `test/Piranha.Tests/ImageSharp/ProcessorTests.cs` | 18-28 |
| `ProcessorTests.GetSizeBytes` | `test/Piranha.Tests/ImageSharp/ProcessorTests.cs` | 30-44 |
| `ProcessorTests.Crop` | `test/Piranha.Tests/ImageSharp/ProcessorTests.cs` | 46-62 |
| `ProcessorTests.Scale` | `test/Piranha.Tests/ImageSharp/ProcessorTests.cs` | 64-80 |
| `ProcessorTests.CropScale` | `test/Piranha.Tests/ImageSharp/ProcessorTests.cs` | 82-98 |
| `MediaMgr.Init` | `test/Piranha.Tests/MediaMgr.cs` | 23-31 |
| `MediaMgr.Cleanup` | `test/Piranha.Tests/MediaMgr.cs` | 37-37 |
| `MediaMgr.GetDocumentMediaType` | `test/Piranha.Tests/MediaMgr.cs` | 39-44 |
| `MediaMgr.GetDocumentContentType` | `test/Piranha.Tests/MediaMgr.cs` | 46-51 |
| `MediaMgr.GetImageMediaType` | `test/Piranha.Tests/MediaMgr.cs` | 53-58 |
| `MediaMgr.GetVideoMediaType` | `test/Piranha.Tests/MediaMgr.cs` | 60-65 |
| `MediaMgr.GetAudioMediaType` | `test/Piranha.Tests/MediaMgr.cs` | 67-72 |
| `MediaMgr.GetAudioContentType` | `test/Piranha.Tests/MediaMgr.cs` | 74-79 |
| `MemCache.Task` | `test/Piranha.Tests/MemCache.cs` | 65-73 |
| `Permissions.Permissions` | `test/Piranha.Tests/Permissions.cs` | 19-38 |
| `Permissions.PermissionCount` | `test/Piranha.Tests/Permissions.cs` | 40-45 |
| `Permissions.AllHasPagePreview` | `test/Piranha.Tests/Permissions.cs` | 47-52 |
| `Permissions.AllHasPostPreview` | `test/Piranha.Tests/Permissions.cs` | 54-59 |
| `Permissions.GetPermissionManagerModuleCount` | `test/Piranha.Tests/Permissions.cs` | 61-64 |
| `Permissions.GetPermissionManagerCount` | `test/Piranha.Tests/Permissions.cs` | 66-71 |
| `Searchable.SearchHtmlField` | `test/Piranha.Tests/Searchable.cs` | 22-32 |
| `Searchable.SearchMarkdownField` | `test/Piranha.Tests/Searchable.cs` | 34-44 |
| `Searchable.SearchStringField` | `test/Piranha.Tests/Searchable.cs` | 46-56 |
| `Searchable.SearchTextField` | `test/Piranha.Tests/Searchable.cs` | 58-68 |
| `Searchable.SearchColumnBlock` | `test/Piranha.Tests/Searchable.cs` | 70-100 |
| `Searchable.SearchHtmlBlock` | `test/Piranha.Tests/Searchable.cs` | 102-115 |
| `Searchable.SearchQuoteBlock` | `test/Piranha.Tests/Searchable.cs` | 117-130 |
| `Searchable.SearchTextBlock` | `test/Piranha.Tests/Searchable.cs` | 132-145 |
| `Serializers.SerializerManager` | `test/Piranha.Tests/Serializers.cs` | 27-33 |
| `Serializers.GetSerializer` | `test/Piranha.Tests/Serializers.cs` | 35-42 |
| `Serializers.UnRegister` | `test/Piranha.Tests/Serializers.cs` | 44-51 |
| `Serializers.SerializeCheckBoxField` | `test/Piranha.Tests/Serializers.cs` | 53-65 |
| `Serializers.DeserializeCheckBoxField` | `test/Piranha.Tests/Serializers.cs` | 67-76 |
| `Serializers.WrongInputCheckBoxField` | `test/Piranha.Tests/Serializers.cs` | 78-87 |
| `Serializers.SerializeDateField` | `test/Piranha.Tests/Serializers.cs` | 89-99 |
| `Serializers.SerializeEmptyDateField` | `test/Piranha.Tests/Serializers.cs` | 101-108 |
| `Serializers.DeserializeDateField` | `test/Piranha.Tests/Serializers.cs` | 110-120 |
| `Serializers.DeserializeEmptyDateField` | `test/Piranha.Tests/Serializers.cs` | 122-129 |
| `Serializers.WrongInputToDateField` | `test/Piranha.Tests/Serializers.cs` | 131-139 |
| `Serializers.SerializeImageField` | `test/Piranha.Tests/Serializers.cs` | 141-152 |
| `Serializers.DeserializeImageField` | `test/Piranha.Tests/Serializers.cs` | 154-162 |
| `Serializers.DeserializeEmptyImageField` | `test/Piranha.Tests/Serializers.cs` | 164-171 |
| `Serializers.WrongInputToImageField` | `test/Piranha.Tests/Serializers.cs` | 173-181 |
| `Serializers.SerializeDocumentField` | `test/Piranha.Tests/Serializers.cs` | 183-194 |
| `Serializers.DeserializeDocumentField` | `test/Piranha.Tests/Serializers.cs` | 196-204 |
| `Serializers.DeserializeEmptyDocumentField` | `test/Piranha.Tests/Serializers.cs` | 206-213 |
| `Serializers.WrongInputToDocumentField` | `test/Piranha.Tests/Serializers.cs` | 215-223 |
| `Serializers.SerializeVideoField` | `test/Piranha.Tests/Serializers.cs` | 225-236 |
| `Serializers.DeserializeVideoField` | `test/Piranha.Tests/Serializers.cs` | 238-246 |
| `Serializers.DeserializeEmptyVideoField` | `test/Piranha.Tests/Serializers.cs` | 248-255 |
| `Serializers.WrongInputToVideoField` | `test/Piranha.Tests/Serializers.cs` | 257-265 |
| `Serializers.SerializeAudioField` | `test/Piranha.Tests/Serializers.cs` | 267-279 |
| `Serializers.DeserializeAudioField` | `test/Piranha.Tests/Serializers.cs` | 281-290 |
| `Serializers.DeserializeEmptyAudioField` | `test/Piranha.Tests/Serializers.cs` | 292-300 |
| `Serializers.WrongInputToAudioField` | `test/Piranha.Tests/Serializers.cs` | 302-311 |
| `Serializers.SerializeMediaField` | `test/Piranha.Tests/Serializers.cs` | 313-324 |
| `Serializers.DeserializeMediaField` | `test/Piranha.Tests/Serializers.cs` | 326-334 |
| `Serializers.DeserializeEmptyMediaField` | `test/Piranha.Tests/Serializers.cs` | 336-343 |
| `Serializers.WrongInputToMediaField` | `test/Piranha.Tests/Serializers.cs` | 345-353 |
| `Serializers.SerializeNumberField` | `test/Piranha.Tests/Serializers.cs` | 355-365 |
| `Serializers.SerializeEmptyNumberField` | `test/Piranha.Tests/Serializers.cs` | 367-374 |
| `Serializers.DeserializeNumberField` | `test/Piranha.Tests/Serializers.cs` | 376-389 |
| `Serializers.DeserializeEmptyNumberField` | `test/Piranha.Tests/Serializers.cs` | 391-398 |
| `Serializers.WrongInputToNumberField` | `test/Piranha.Tests/Serializers.cs` | 400-408 |
| `Serializers.SerializeStringField` | `test/Piranha.Tests/Serializers.cs` | 410-421 |
| `Serializers.DeserializeStringField` | `test/Piranha.Tests/Serializers.cs` | 423-431 |
| `Serializers.WrongInputStringField` | `test/Piranha.Tests/Serializers.cs` | 433-441 |
| `Serializers.SerializePageField` | `test/Piranha.Tests/Serializers.cs` | 443-454 |
| `Serializers.DeserializePageField` | `test/Piranha.Tests/Serializers.cs` | 456-464 |
| `Serializers.WrongInputPageField` | `test/Piranha.Tests/Serializers.cs` | 466-474 |
| `Serializers.SerializePostField` | `test/Piranha.Tests/Serializers.cs` | 476-487 |
| `Serializers.DeserializePostField` | `test/Piranha.Tests/Serializers.cs` | 489-497 |
| `Serializers.WrongInputPostField` | `test/Piranha.Tests/Serializers.cs` | 499-507 |
| `Serializers.SerializeSelectField` | `test/Piranha.Tests/Serializers.cs` | 509-519 |
| `Serializers.DeserializeSelectField` | `test/Piranha.Tests/Serializers.cs` | 521-528 |
| `Serializers.DeserializeEmptySelectField` | `test/Piranha.Tests/Serializers.cs` | 530-538 |
| `AliasTestsMemoryCache.Task` | `test/Piranha.Tests/Services/AliasTests.cs` | 21-25 |
| `AliasTestsDistributedCache.Task` | `test/Piranha.Tests/Services/AliasTests.cs` | 31-35 |
| `AliasTests.IsCached` | `test/Piranha.Tests/Services/AliasTests.cs` | 105-112 |
| `AliasTests.Task` | `test/Piranha.Tests/Services/AliasTests.cs` | 351-362 |
| `CommentTestsMemoryCache.Task` | `test/Piranha.Tests/Services/CommentTests.cs` | 23-27 |
| `CommentTestsDistributedCache.Task` | `test/Piranha.Tests/Services/CommentTests.cs` | 33-37 |
| `CommentTests.IsCached` | `test/Piranha.Tests/Services/CommentTests.cs` | 139-148 |
| `CommentTests.Task` | `test/Piranha.Tests/Services/CommentTests.cs` | 385-410 |
| `ContentTestsMemoryCache.Task` | `test/Piranha.Tests/Services/ContentTests.cs` | 24-28 |
| `ContentTestsDistributedCache.Task` | `test/Piranha.Tests/Services/ContentTests.cs` | 34-38 |
| `ContentTests.Task` | `test/Piranha.Tests/Services/ContentTests.cs` | 198-211 |
| `MediaTestsMemoryCache.Task` | `test/Piranha.Tests/Services/MediaTests.cs` | 21-25 |
| `MediaTestsDistributedCache.Task` | `test/Piranha.Tests/Services/MediaTests.cs` | 31-35 |
| `MediaTests.IsCached` | `test/Piranha.Tests/Services/MediaTests.cs` | 149-158 |
| `MediaTests.Task` | `test/Piranha.Tests/Services/MediaTests.cs` | 340-347 |
| `PageTestsMemoryCache.Task` | `test/Piranha.Tests/Services/PageTests.cs` | 26-30 |
| `PageTestsDistributedCache.Task` | `test/Piranha.Tests/Services/PageTests.cs` | 36-40 |
| `MyFourthField.Init` | `test/Piranha.Tests/Services/PageTests.cs` | 68-71 |
| `PageTests.IsCached` | `test/Piranha.Tests/Services/PageTests.cs` | 279-288 |
| `PageTests.Task` | `test/Piranha.Tests/Services/PageTests.cs` | 1129-1140 |
| `PageTypeTestsMemoryCache.Task` | `test/Piranha.Tests/Services/PageTypeTests.cs` | 21-25 |
| `PageTypeTestsDistributedCache.Task` | `test/Piranha.Tests/Services/PageTypeTests.cs` | 31-35 |
| `PageTypeTests.IsCached` | `test/Piranha.Tests/Services/PageTypeTests.cs` | 163-172 |
| `PageTypeTests.Task` | `test/Piranha.Tests/Services/PageTypeTests.cs` | 246-257 |
| `ParamTestsMemoryCache.Task` | `test/Piranha.Tests/Services/ParamTests.cs` | 22-26 |
| `ParamTestsDistributedCache.Task` | `test/Piranha.Tests/Services/ParamTests.cs` | 32-36 |
| `ParamTests.IsCached` | `test/Piranha.Tests/Services/ParamTests.cs` | 85-94 |
| `ParamTests.Task` | `test/Piranha.Tests/Services/ParamTests.cs` | 235-246 |
| `PostTestsMemoryCache.Task` | `test/Piranha.Tests/Services/PostTests.cs` | 26-30 |
| `PostTestsDistributedCache.Task` | `test/Piranha.Tests/Services/PostTests.cs` | 36-40 |
| `MyFourthField.Init` | `test/Piranha.Tests/Services/PostTests.cs` | 67-70 |
| `PostTests.IsCached` | `test/Piranha.Tests/Services/PostTests.cs` | 241-250 |
| `PostTests.Task` | `test/Piranha.Tests/Services/PostTests.cs` | 814-824 |
| `PostTypeTestsMemoryCache.Task` | `test/Piranha.Tests/Services/PostTypeTests.cs` | 21-25 |
| `PostTypeTestsDistributedCache.Task` | `test/Piranha.Tests/Services/PostTypeTests.cs` | 31-35 |
| `PostTypeTests.IsCached` | `test/Piranha.Tests/Services/PostTypeTests.cs` | 163-172 |
| `PostTypeTests.Task` | `test/Piranha.Tests/Services/PostTypeTests.cs` | 246-257 |
| `SiteTestsMemoryCache.Task` | `test/Piranha.Tests/Services/SiteTests.cs` | 25-29 |
| `SiteTestsDistributedCache.Task` | `test/Piranha.Tests/Services/SiteTests.cs` | 35-39 |
| `SiteTests.IsCached` | `test/Piranha.Tests/Services/SiteTests.cs` | 192-200 |
| `SiteTests.Task` | `test/Piranha.Tests/Services/SiteTests.cs` | 606-615 |
| `SiteTypeTestsMemoryCache.Task` | `test/Piranha.Tests/Services/SiteTypeTests.cs` | 21-25 |
| `SiteTypeTestsDistributedCache.Task` | `test/Piranha.Tests/Services/SiteTypeTests.cs` | 31-35 |
| `SiteTypeTests.IsCached` | `test/Piranha.Tests/Services/SiteTypeTests.cs` | 162-171 |
| `SiteTypeTests.Task` | `test/Piranha.Tests/Services/SiteTypeTests.cs` | 245-256 |
| `Sitemaps.Init` | `test/Piranha.Tests/Sitemaps.cs` | 22-40 |
| `Sitemaps.Cleanup` | `test/Piranha.Tests/Sitemaps.cs` | 42-45 |
| `Sitemaps.GetNoNavigationTitle` | `test/Piranha.Tests/Sitemaps.cs` | 47-52 |
| `Sitemaps.GetNavigationTitle` | `test/Piranha.Tests/Sitemaps.cs` | 54-59 |
| `Sitemaps.GetPartial` | `test/Piranha.Tests/Sitemaps.cs` | 61-68 |
| `Sitemaps.GetPartialMissing` | `test/Piranha.Tests/Sitemaps.cs` | 70-75 |
| `Sitemaps.HasChild` | `test/Piranha.Tests/Sitemaps.cs` | 77-80 |
| `Sitemaps.HasChildMissing` | `test/Piranha.Tests/Sitemaps.cs` | 82-85 |
| `Sitemaps.GetBreadcrumb` | `test/Piranha.Tests/Sitemaps.cs` | 87-95 |
| `Sitemaps.GetBreadcrumbMissing` | `test/Piranha.Tests/Sitemaps.cs` | 97-102 |
| `Taxonomies.StringToTaxonomy` | `test/Piranha.Tests/Taxonomies.cs` | 17-25 |
| `DeepClone.WithBoolean` | `test/Piranha.Tests/Utils/DeepClone.cs` | 18-29 |
| `DeepClone.WithAliasNull` | `test/Piranha.Tests/Utils/DeepClone.cs` | 31-42 |
| `DeepClone.WithAliasObject` | `test/Piranha.Tests/Utils/DeepClone.cs` | 44-55 |
| `ETag.UniqueById` | `test/Piranha.Tests/Utils/ETag.cs` | 17-25 |
| `ETag.UniqueByDate` | `test/Piranha.Tests/Utils/ETag.cs` | 27-36 |
| `ETag.EqualTags` | `test/Piranha.Tests/Utils/ETag.cs` | 38-47 |
| `FormatBytes.FormatBytes` | `test/Piranha.Tests/Utils/FormatBytes.cs` | 20-22 |
| `FormatBytes.FormatToBytes` | `test/Piranha.Tests/Utils/FormatBytes.cs` | 24-29 |
| `FormatBytes.FormatToKB` | `test/Piranha.Tests/Utils/FormatBytes.cs` | 31-36 |
| `FormatBytes.FormatToMB` | `test/Piranha.Tests/Utils/FormatBytes.cs` | 38-43 |
| `FormatBytes.FormatToGB` | `test/Piranha.Tests/Utils/FormatBytes.cs` | 45-50 |
| `InternalId.ToTitleCase` | `test/Piranha.Tests/Utils/InternalId.cs` | 18-21 |
| `Slug.ToLowerCase` | `test/Piranha.Tests/Utils/Slug.cs` | 17-20 |
| `Slug.Trim` | `test/Piranha.Tests/Utils/Slug.cs` | 22-25 |
| `Slug.ReplaceWhitespace` | `test/Piranha.Tests/Utils/Slug.cs` | 27-30 |
| `Slug.ReplaceDoubleDashes` | `test/Piranha.Tests/Utils/Slug.cs` | 32-36 |
| `Slug.TrimDashes` | `test/Piranha.Tests/Utils/Slug.cs` | 38-41 |
| `Slug.ReplaceLatinCharacters` | `test/Piranha.Tests/Utils/Slug.cs` | 43-121 |
| `Slug.ReplaceGreekCharacters` | `test/Piranha.Tests/Utils/Slug.cs` | 123-203 |
| `Slug.ReplaceTurkishCharacters` | `test/Piranha.Tests/Utils/Slug.cs` | 205-228 |
| `Slug.ReplaceCyrillicCharacters` | `test/Piranha.Tests/Utils/Slug.cs` | 230-315 |
| `Slug.ReplaceKazakhCharacters` | `test/Piranha.Tests/Utils/Slug.cs` | 317-344 |
| `Slug.ReplaceCzechCharacters` | `test/Piranha.Tests/Utils/Slug.cs` | 346-375 |
| `Slug.ReplacePolishCharacters` | `test/Piranha.Tests/Utils/Slug.cs` | 377-405 |
| `Slug.ReplaceLatvianCharacters` | `test/Piranha.Tests/Utils/Slug.cs` | 407-440 |
| `Slug.ReplaceSerbianCharacters` | `test/Piranha.Tests/Utils/Slug.cs` | 442-471 |
| `Slug.ReplaceCurrencyCharacters` | `test/Piranha.Tests/Utils/Slug.cs` | 473-518 |
| `Slug.ReplaceSymbolCharacters` | `test/Piranha.Tests/Utils/Slug.cs` | 520-550 |
| `Slug.RemoveSlashesForNonHierarchical` | `test/Piranha.Tests/Utils/Slug.cs` | 552-555 |
| `Subset.WithStart` | `test/Piranha.Tests/Utils/Subset.cs` | 17-25 |
| `Subset.WithStartAndEnd` | `test/Piranha.Tests/Utils/Subset.cs` | 27-35 |
| `Subset.LengthExceeded` | `test/Piranha.Tests/Utils/Subset.cs` | 37-45 |
| `UI.Init` | `test/Piranha.Tests/Utils/UI.cs` | 22-27 |
| `UI.Cleanup` | `test/Piranha.Tests/Utils/UI.cs` | 33-33 |
| `UI.FirstParagraphString` | `test/Piranha.Tests/Utils/UI.cs` | 35-40 |
| `UI.NoFirstParagraphString` | `test/Piranha.Tests/Utils/UI.cs` | 42-47 |
| `UI.FirstParagraphMarkdown` | `test/Piranha.Tests/Utils/UI.cs` | 49-54 |
| `UI.NoFirstParagraphMarkdown` | `test/Piranha.Tests/Utils/UI.cs` | 56-61 |
| `UI.FirstParagraphHtml` | `test/Piranha.Tests/Utils/UI.cs` | 63-68 |
| `UI.NoFirstParagraphHtml` | `test/Piranha.Tests/Utils/UI.cs` | 70-75 |
| `UI.IApi` | `test/Piranha.Tests/Utils/UI.cs` | 77-101 |

