#region License
// Copyright (c) .NET Foundation and contributors.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
// http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.
//
// The latest version of this file can be found at https://github.com/FluentValidation/FluentValidation
#endregion
namespace FluentValidation.Internal;

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

/// <summary>
/// Assists in the construction of validation messages.
/// </summary>
public partial class MessageFormatter {
	readonly Dictionary<string, object> _placeholderValues = new(2);

	[GeneratedRegex("{([^{}:]+)(?::([^{}]+))?}")]
	private static partial Regex KeyRegex();

	/// <summary>
	/// Default Property Name placeholder.
	/// </summary>
	public const string PropertyName = "PropertyName";

	/// <summary>
	/// Default Property Value placeholder.
	/// </summary>
	public const string PropertyValue = "PropertyValue";

	/// <summary>
	/// Adds a value for a validation message placeholder.
	/// </summary>
	/// <param name="name"></param>
	/// <param name="value"></param>
	/// <returns></returns>
	public MessageFormatter AppendArgument(string name, object value) {
		_placeholderValues[name] = value;
		return this;
	}

	/// <summary>
	/// Appends a property name to the message.
	/// </summary>
	/// <param name="name">The name of the property</param>
	/// <returns></returns>
	public MessageFormatter AppendPropertyName(string name) {
		return AppendArgument(PropertyName, name);
	}

	/// <summary>
	/// Appends a property value to the message.
	/// </summary>
	/// <param name="value">The value of the property</param>
	/// <returns></returns>
	public MessageFormatter AppendPropertyValue(object value) {
		return AppendArgument(PropertyValue, value);
	}

	/// <summary>
	/// Constructs the final message from the specified template.
	/// </summary>
	/// <param name="messageTemplate">Message template</param>
	/// <returns>The message with placeholders replaced with their appropriate values</returns>
	public virtual string BuildMessage(string messageTemplate) {
		if (messageTemplate == null) {
			// Keep the exception that Regex.Replace throws for a null input.
			return KeyRegex().Replace(messageTemplate, m => m.Value);
		}

		// This loop finds the same matches as KeyRegex, but it does not allocate a Match for each placeholder.
		// A key is 1 or more chars other than '{', '}' and ':'. A format is 1 or more chars other than '{' and '}'.
		var length = messageTemplate.Length;
		var start = messageTemplate.IndexOf('{');
		var builder = default(DefaultInterpolatedStringHandler);
		var replaced = false;
		var copied = 0;

		while (start >= 0) {
			var keyStart = start + 1;
			var i = keyStart;
			while (i < length && messageTemplate[i] is not ('{' or '}' or ':')) {
				i++;
			}

			var keyEnd = i;
			var formatStart = -1;
			var matchEnd = -1;

			if (keyEnd > keyStart && i < length) {
				if (messageTemplate[i] == '}') {
					matchEnd = i + 1;
				}
				else if (messageTemplate[i] == ':') {
					var j = i + 1;
					while (j < length && messageTemplate[j] is not ('{' or '}')) {
						j++;
					}

					if (j > i + 1 && j < length && messageTemplate[j] == '}') {
						formatStart = i + 1;
						matchEnd = j + 1;
					}
				}
			}

			if (matchEnd < 0) {
				// No match at this '{'. Try again at the next '{'.
				start = messageTemplate.IndexOf('{', start + 1);
				continue;
			}

			var key = messageTemplate.Substring(keyStart, keyEnd - keyStart);

			if (_placeholderValues.TryGetValue(key, out var value)) {
				var replacement = formatStart < 0
					? value?.ToString()
					: string.Format(string.Concat("{0:", messageTemplate.AsSpan(formatStart, matchEnd - 1 - formatStart), "}"), value);

				if (!replaced) {
					builder = new DefaultInterpolatedStringHandler(0, 0);
					replaced = true;
				}

				builder.AppendFormatted(messageTemplate.AsSpan(copied, start - copied));
				if (replacement != null) {
					builder.AppendLiteral(replacement);
				}

				copied = matchEnd;
			}

			start = matchEnd < length ? messageTemplate.IndexOf('{', matchEnd) : -1;
		}

		if (!replaced) {
			// No placeholder has a value, so the message is the template.
			return messageTemplate;
		}

		builder.AppendFormatted(messageTemplate.AsSpan(copied));
		return builder.ToStringAndClear();
	}

	/// <summary>
	/// Additional placeholder values
	/// </summary>
	public Dictionary<string, object> PlaceholderValues => _placeholderValues;

	internal void Reset() {
		_placeholderValues.Clear();
	}
}
