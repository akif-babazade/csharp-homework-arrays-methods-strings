# Ev tapşırığı: Metodlar, massivlər və sətirlərlə işləmə

C# dilində 9 kiçik metodun həlli (10 dekabr ev tapşırığı, Code Academy qrup SE201). Bütün metodlar `Program.cs` faylındadır, `Main` isə hər birini nümunə ilə yoxlayır.

## Metodlar

| № | Metod | Nə edir | Nümunə |
|---|-------|---------|--------|
| 1 | `MakePositive(int[] arr)` | Massivdəki mənfi ədədləri müsbətə çevirir (massiv `null` ola bilməz) | `{-1, 2, -3}` → `{1, 2, 3}` |
| 2 | `Repeat(string word, int count = 1)` | Sözü təkrarlayır, say verilməsə 1 dəfə | `Repeat("Ha!", 2)` → `Ha!Ha!` |
| 3 | `RemoveDuplicateChars(string text)` | Təkrarlanan simvolları silir, ilk gələn qalır | `programming` → `progamin` |
| 4 | `PrintWords(string text)` | Sözləri boşluğa görə ayrı-ayrı yazdırır | |
| 5 | `PrintFirstFour(string text)` | İlk 4 hərfi yazdırır (qısadırsa hamısını) | `Programlasdirma` → `Prog` |
| 6 | `GetDomain(string email)` | Email-in domen hissəsini qaytarır | `test@code.edu.az` → `code.edu.az` |
| 7 | `IsOnlyLetters(string text)` | Yalnız hərflərdən ibarətdirmi? | `Salam` → `True`, `Salam1` → `False` |
| 8 | `Capitalize(string text)` | İlk hərf böyük, qalanları kiçik | `saLAm nEceSen` → `Salam necesen` |
| 9 | `GetNames(string[] fullNames)` | Ad-soyad siyahısından yalnız adların siyahısı | |

## İşə salmaq

[.NET 10 SDK](https://dotnet.microsoft.com/download) lazımdır.

```bash
git clone https://github.com/akif-babazade/csharp-homework-arrays-methods-strings.git
cd csharp-homework-arrays-methods-strings/"dekabr 10 ev tapsirigi"
dotnet run
```

Və ya `dekabr 10 ev tapsirigi.slnx` faylını Visual Studio-da açıb **F5** basın.

## Texnologiyalar

C# · .NET 10 · Konsol tətbiqi
