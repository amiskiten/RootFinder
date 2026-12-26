using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace RootFinder.Services;

[JsonSerializable(typeof(string))]
internal partial class AppJsonContext : JsonSerializerContext;