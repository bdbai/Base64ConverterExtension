// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace Base64ConverterExtension;

public partial class Base64ConverterExtensionCommandsProvider : CommandProvider
{
    private readonly ICommandItem[] _commands;

    public Base64ConverterExtensionCommandsProvider()
    {
        DisplayName = "Base64 Encoding Converter";
        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
        _commands = [
            new CommandItem(new Base64ConverterExtensionPage()) { Title = DisplayName },
        ];
    }

    public override ICommandItem[] TopLevelCommands()
    {
        return _commands;
    }

}
