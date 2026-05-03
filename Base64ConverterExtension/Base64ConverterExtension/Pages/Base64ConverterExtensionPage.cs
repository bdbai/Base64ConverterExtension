// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Base64ConverterExtension.Commands;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using System;
using System.Buffers.Text;
using System.Text;

namespace Base64ConverterExtension;

internal sealed partial class Base64ConverterExtensionPage : DynamicListPage
{
    private string? TextContent;

    public Base64ConverterExtensionPage()
    {
        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
        Title = "Base64 Encoding Converter";
        Name = "Open";
    }

    private record struct DecodeResult(bool IsUrlSafe, string DecodedText);

    private static DecodeResult? DecodeBase64(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return null;
        }
        bool isUrlSafe;
        byte[] bytesContent;
        try
        {
            bytesContent = Convert.FromBase64String(text.Trim());
            isUrlSafe = false;
        }
        catch (FormatException)
        {
            try
            {
                bytesContent = Base64Url.DecodeFromChars(text);
                isUrlSafe = true;
            }
            catch (FormatException)
            {
                return null;
            }
        }

        try
        {
            var decodedText = Encoding.UTF8.GetString(bytesContent);
            return new(isUrlSafe, decodedText);
        }
        catch (Exception)
        {
            return null;
        } // TODO: non-UTF-8 content
    }

    private static IListItem[] ConvertToBase64Items(string? inputText)
    {
        if (string.IsNullOrEmpty(inputText))
        {
            return [new ListItem(new NoOpCommand()) {
                Title = "Type text to encode or decode",
            }];
        }

        var inputData = Encoding.UTF8.GetBytes(inputText);
        var base64Encoded = Convert.ToBase64String(inputData);
        var base64UrlSafeEncoded = Base64Url.EncodeToString(inputData);
        var base64DecodeResult = DecodeBase64(inputText);
        IListItem[] encodeItems = [
            new ListItem(new CopyTextAndHideCommand(base64Encoded)) {
                Title = $"Copy {base64Encoded}",
                Subtitle = "Encoded as Base64 (Standard)",
            },
            new ListItem(new CopyTextAndHideCommand(base64UrlSafeEncoded)) {
                Title = $"Copy {base64UrlSafeEncoded}",
                Subtitle = "Encoded as Base64 (URL-safe)"
            },
            ];
        return base64DecodeResult switch
        {
            null => encodeItems,
            { IsUrlSafe: false, DecodedText: var decoded } => [
                new ListItem(new CopyTextAndHideCommand(decoded)) {
                    Title = $"Copy {decoded}",
                    Subtitle = "Decoded as Base64 (Standard)"
                },
                ..encodeItems
                ],
            { IsUrlSafe: true, DecodedText: var decoded } => [
                new ListItem(new CopyTextAndHideCommand(decoded)) {
                    Title = $"Copy {decoded}",
                    Subtitle = "Decoded as Base64 (URL-safe)"
                },
                ..encodeItems
                ],
        };
    }

    public override IListItem[] GetItems()
    {
        var textContent = TextContent;
        return ConvertToBase64Items(textContent);
    }

    public override void UpdateSearchText(string oldSearch, string newSearch)
    {
        if (oldSearch != newSearch)
        {
            TextContent = newSearch;
            RaiseItemsChanged();
        }
    }
}
