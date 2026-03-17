using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.GameInfo.Objects;

namespace MegaCrit.Sts2.GameInfo;

[JsonSourceGenerationOptions(WriteIndented = true, PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, IncludeFields = true, Converters = new Type[] { typeof(ModelIdMetricsConverter) })]
[JsonSerializable(typeof(List<IGameInfo>))]

internal partial class GameInfoUploaderSerializerContext : JsonSerializerContext
{
}
