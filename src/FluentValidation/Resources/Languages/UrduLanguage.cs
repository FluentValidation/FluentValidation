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

#pragma warning disable 618

namespace FluentValidation.Resources;

internal class UrduLanguage {
	public const string Culture = "ur";

	public static string GetTranslation(string key) => key switch {
		"EmailValidator" => "'{PropertyName}' ایک درست ای میل پتہ نہیں ہے۔",
		"GreaterThanOrEqualValidator" => "'{PropertyName}' کو '{ComparisonValue}' کے برابر یا اس سے زیادہ ہونا چاہیے۔",
		"GreaterThanValidator" => "'{PropertyName}' کو '{ComparisonValue}' سے زیادہ ہونا چاہیے۔",
		"LengthValidator" => "'{PropertyName}' کی لمبائی {MinLength} اور {MaxLength} حروف کے درمیان ہونی چاہیے۔ آپ نے {TotalLength} حروف درج کیے ہیں۔",
		"MinimumLengthValidator" => "'{PropertyName}' کی لمبائی کم از کم {MinLength} حروف ہونی چاہیے۔ آپ نے {TotalLength} حروف درج کیے ہیں۔",
		"MaximumLengthValidator" => "'{PropertyName}' کی لمبائی زیادہ سے زیادہ {MaxLength} حروف ہونی چاہیے۔ آپ نے {TotalLength} حروف درج کیے ہیں۔",
		"LessThanOrEqualValidator" => "'{PropertyName}' کو '{ComparisonValue}' کے برابر یا اس سے کم ہونا چاہیے۔",
		"LessThanValidator" => "'{PropertyName}' کو '{ComparisonValue}' سے کم ہونا چاہیے۔",
		"NotEmptyValidator" => "'{PropertyName}' کو خالی نہیں ہونا چاہیے۔",
		"NotEqualValidator" => "'{PropertyName}' کو '{ComparisonValue}' کے برابر نہیں ہونا چاہیے۔",
		"NotNullValidator" => "'{PropertyName}' کو خالی نہیں ہونا چاہیے۔",
		"PredicateValidator" => "'{PropertyName}' کے لیے مخصوص شرط پوری نہیں ہوئی۔",
		"AsyncPredicateValidator" => "'{PropertyName}' کے لیے مخصوص شرط پوری نہیں ہوئی۔",
		"RegularExpressionValidator" => "'{PropertyName}' درست فارمیٹ میں نہیں ہے۔",
		"EqualValidator" => "'{PropertyName}' کو '{ComparisonValue}' کے برابر ہونا چاہیے۔",
		"ExactLengthValidator" => "'{PropertyName}' کی لمبائی {MaxLength} حروف ہونی چاہیے۔ آپ نے {TotalLength} حروف درج کیے ہیں۔",
		"InclusiveBetweenValidator" => "'{PropertyName}' کو {From} اور {To} کے درمیان ہونا چاہیے۔ آپ نے {PropertyValue} درج کیا ہے۔",
		"ExclusiveBetweenValidator" => "'{PropertyName}' کو {From} اور {To} کے درمیان (ان دونوں کے علاوہ) ہونا چاہیے۔ آپ نے {PropertyValue} درج کیا ہے۔",
		"CreditCardValidator" => "'{PropertyName}' درست کریڈٹ کارڈ نمبر نہیں ہے۔",
		"ScalePrecisionValidator" => "'{PropertyName}' میں کل {ExpectedPrecision} سے زیادہ ہندسے نہیں ہونے چاہئیں، جن میں {ExpectedScale} اعشاری ہندسوں کی گنجائش ہے۔ {Digits} ہندسے اور {ActualScale} اعشاری ہندسے ملے۔",
		"EmptyValidator" => "'{PropertyName}' کو خالی ہونا چاہیے۔",
		"NullValidator" => "'{PropertyName}' کو خالی ہونا چاہیے۔",
		"EnumValidator" => "'{PropertyName}' کی مقداروں کی حد میں '{PropertyValue}' شامل نہیں ہے۔",
		// Additional fallback messages used by clientside validation integration.
		"Length_Simple" => "'{PropertyName}' کی لمبائی {MinLength} اور {MaxLength} حروف کے درمیان ہونی چاہیے۔",
		"MinimumLength_Simple" => "'{PropertyName}' کی لمبائی کم از کم {MinLength} حروف ہونی چاہیے۔",
		"MaximumLength_Simple" => "'{PropertyName}' کی لمبائی زیادہ سے زیادہ {MaxLength} حروف ہونی چاہیے۔",
		"ExactLength_Simple" => "'{PropertyName}' کی لمبائی {MaxLength} حروف ہونی چاہیے۔",
		"InclusiveBetween_Simple" => "'{PropertyName}' کو {From} اور {To} کے درمیان ہونا چاہیے۔",
		_ => null,
	};
}
