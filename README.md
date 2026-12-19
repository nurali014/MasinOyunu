# Manelərdən qaçan maşın oyunu

Sərbəst iş, mövzu 24. C# Windows Forms (.NET 8).

Oyunçu 4 zolaqlı yolda maşını idarə edir, maneələrdən qaçır və sikkə yığır. 3 can var, hər 12 keçilən maneədən sonra səviyyə və sürət artır. Ən yaxşı 10 nəticə yadda saxlanılır.

## İşə salmaq

1. `MasinOyunu.sln` faylını Visual Studio 2022-də açın (".NET desktop development" paketi lazımdır).
2. `F5` basın.

## İdarəetmə

| Düymə | Nə edir |
|---|---|
| Ox düymələri və ya W A S D | Maşını hərəkət etdirir |
| P | Pauza |
| R | Yenidən başlayır |
| Esc | Menyuya qayıdır |

## Qovluqlar

- `Forms`: menyu, oyun və rekordlar pəncərələri
- `Core`: oyunun məntiqi, yol və parametrlər
- `Models`: maşın, maneələr və bonuslar
- `Data`: rekordların JSON faylında saxlanması
