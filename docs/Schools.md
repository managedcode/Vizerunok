[Ukrainian guide](Schools.uk.md) · [Vizerunok](../README.md)

# Ornament catalogue

## Two groups

**Historical patterns** belong to community traditions. A name alone chooses from this group. “Before 1950” marks local use documented before that year. “Recorded later” marks a later record or account. The year of the record tells us when someone wrote about the tradition, which may be older.

**Modern patterns** are new or modernised designs. Each credits the author, year, place and inspiration and explains why we may publish it. Find their keys with `vizerunok schools --group modern` and choose one with `--school KEY`. Adding them leaves name selection unchanged.

## How a name becomes a pattern

The 33 rosettes in `Letters` form a modern alphabet designed for Vizerunok. Latin spellings are read by sound, starting with the longest groups. Accents and apostrophes add no signs. A digit contributes its value plus one, a separator zero. Without letters or digits the generator derives three signs from the text.

Add the Ukrainian alphabet positions of all the letters, multiply the sum by four and divide by 15 — remainders 0–2, 3–5, 6–9, 10–12 and 13–14 give one, two, three, four and five ornaments respectively.

The [name list and sources](../src/ManagedCode.Vizerunok/names.json) link spellings to places through published records. Ukrainian spellings and their Ukrainian variants take priority. If names share a Latin spelling, the entry that lists it first in `en` wins. File order breaks ties. Repeating a spelling in one entry has no effect.

The first word chooses the lead from the first listed region with historical ornaments. Without a regional match, including for `everywhere`, the first eligible letter leads. A letter matches the start of any word of three or more letters in the Ukrainian title. Keep each distinct letter in order of first appearance. In a full name, the surname goes next, then the first name, and so on. Two names joined with `+` or `&` take the same turns. Return to the start as needed, skipping schools already used. When no letters match, draw from the remaining historical catalogue.

For reproducible choices, sort eligible keys in ordinal order. Each part has its own index, the sum of its sign numbers plus each number multiplied by its position starting at one. Ignore separators when counting positions. For a regional lead add twice the length of the first word. For a letter add 33 times its zero-based position and the number of completed rounds. Take the remainder modulo the number of available choices, counting from zero. For partners of a single word, allow at least twelve slots so a common letter with few matches does not dominate. On an empty slot try the next letter. If a whole pass is empty, repeat without the extra slots.

With one school, start at the top left below the border. Follow the straight rows from left to right and top to bottom. A short name repeats. A cross marks a space, hyphen or empty diamond. For two names joined with `+` or `&`, read alternate rows. In a mix, read the signs above or below the broad central band. A gap separates the names. The ordered partners form pairs of bands from the signs to the outer edges. A nonzero `Variation` changes drawing choices after school selection.

<a id="interpretation"></a>

## Reading the evidence

The name selects a modern composition. It says nothing about ancestry. A transcription follows a particular object or plate. Some photographs resolve blocks of colour but leave individual stitches uncertain. The linked drawing file records the detail, credit and limits. An interpretation adapts a documented motif. Our layouts and screen colours are modern choices.

The date gives the earliest evidence identified here. The entry may describe an earlier period than the particular drawing. Registration dates only record recognition. A collecting locality can differ from the workshop. The source lists give titles in English. Numbers link to the evidence for each statement.

<a id="changes"></a>

## Changes in 0.8.0

Seven keys were removed. The dates and drawings below explain how we distinguished a community tradition from a single design.

- The account of [`tavriia`](<https://ocnt.com.ua/tavrijskij-rozpis-divo-prichornomorya/>) depends on later recollections. The material for [`samchykivka`](<https://www.ukrainer.net/samchykivskyy-rozpys/>) gives no identifiable pre-1950 house, object or survey plate.
- [`panianky`](<https://mincult.gov.ua/news/tradycziyu-vypikannya-rizdvyanyh-pryanykiv-na-slobozhanshhyni-vnesly-do-naczionalnogo-pereliku-nematerialnoyi-spadshhyny-ukrayiny/>) is decorated Christmas baking. The catalogue at the time excluded food. It now accepts decorated gingerbread.
- [`gagauz`](<https://dspace.onu.edu.ua/server/api/core/bitstreams/378621ba-8a80-471f-abd7-b8a786dba36d/content#page=4>) describes changes in carpet fashion. The [local collection](<https://thegard.city/articles/486370/hto-taki-gagauzi-z-odeschini>) in Vynohradivka lacks a dated example establishing a pre-1950 Odesa pattern.
- The [regional centre](<https://bukcentre.cv.ua/index.php/tradytsiina-kultura/tradytsiini-remesla/5559-bessarabs-ke-goncharstvo-ta-samobutnya-tvorchist-ivana-gonchara.html>) documents pottery in `kobolchyn`. Its burnished black bowl and wire-bound vessel are undated.
- [`ruzha`](<https://omeka.nibu.kyiv.ua/files/original/69473cde95461e6d55795080c0fc78fe58cbefa2.pdf#page=148>) and [`sorokoklyn`](<https://omeka.nibu.kyiv.ua/files/original/69473cde95461e6d55795080c0fc78fe58cbefa2.pdf#page=149>) identify individual designs. Kulzhynskyi’s [plate XVIII](<https://omeka.nibu.kyiv.ua/files/original/69473cde95461e6d55795080c0fc78fe58cbefa2.pdf#page=208>) includes no. 1221 from around Nemyriv, Podillia. The [Kosiv examples](#hutsul-pysanka) have their own museum records.

The report on [`tsvitne`](<https://babayelka.kr.ua/news/82-traditsiini-vishiti-sorochki-kirovohradschini-istoriia-ta-elementi>) describes a shirt assembled from two parts. It gives no secure date for the berry embroidery. The [Holovanivsk district shirt](#holovanivsk) has a museum date. [Trypillia](#trypillia) remains a separately labelled archaeological entry.

## Historical patterns

[Petrykivka painting](#petrykivka) · [Krolevets weaving](#krolevets) · [Kosiv ceramics](#kosiv) · [Hutsul embroidery](#hutsul) · [Trypillia archaeological ornament](#trypillia) · [Klembivka nyz embroidery](#podillia) · [Örnek](#ornek) · [Boiko embroidery](#boiko) · [Yavoriv toy painting](#yavoriv) · [Volyn embroidery](#volyn) · [Borshchiv embroidery](#borshchiv) · [Opishnia ceramics](#opishnia) · [Polissia embroidery](#polissia) · [Vytynanka paper cutting](#vytynanka) · [Chernihiv embroidery](#chernihiv) · [Poltava embroidery](#poltava) · [Bubnivka ceramics](#bubnivka) · [Poltava floral carpets of Reshetylivka](#kylym) · [Lemko pysanka](#lemko) · [Horodok stitch](#horodok) · [Lizhnyk wool weaving](#lizhnyk) · [Ikanycha pysanka](#ikanycha) · [Lemko bead collar](#kryvulka) · [Hutsul wood carving](#rizba) · [Hutsul brasswork](#mosiazh) · [Plakhty of Chernihiv region](#plakhta) · [Kharkiv kots carpets](#kots) · [Bereg weaving and cross-stitch](#bereg) · [Vybiika block printing](#vybiika) · [Azov Bulgarian silk towels](#hirsivka) · [Bird motifs of Holovanivsk district](#holovanivsk) · [Hutsul pysanky of the Kosiv area](#hutsul-pysanka) · [Shirtfront from Kozatska Sloboda](#kozatska) · [Zaporizhzhia scroll bands](#malynivka) · [Narodychi woven icon towels](#narodychi) · [Rudivka sleeve, 1914](#rudivka) · [Embroidered towels of Subotiv](#subotiv) · [Rose sleeves from the Volnovakha area](#volnovakha) · [Zhubrovychi shirts with woven hems](#zhubrovychi) · [Red tree rushnyky of Zolotonosha](#zolotonosha)

<a id="petrykivka"></a>

## Petrykivka painting

[`petrykivka`](../src/ManagedCode.Vizerunok/patterns/petrykivka/pattern.json) · Petrykivka, Dnipropetrovsk oblast [1](<https://ich.unesco.org/en/RL/petrykivka-decorative-painting-as-a-phenomenon-of-the-ukrainian-ornamental-folk-art-00893>) [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%B5%D1%82%D1%80%D0%B8%D0%BA%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%80%D0%BE%D0%B7%D0%BF%D0%B8%D1%81>)

**Earliest evidence** — The museum holds copies of wall paintings made in 1913. [3](<https://www.museum.dp.ua/uk/petrikovka/>)

Tetiana Pata taught at the decorative painting school. The heritage portal dates its opening to 1935 and the encyclopedia to 1936. [4](<https://authenticukraine.com.ua/blog/petrikivskij-rozpis>) [5](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CP%5CE%5CPetrykivkapainting.htm>) [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%B5%D1%82%D1%80%D0%B8%D0%BA%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%80%D0%BE%D0%B7%D0%BF%D0%B8%D1%81>) UNESCO inscribed Petrykivka painting in 2013. [1](<https://ich.unesco.org/en/RL/petrykivka-decorative-painting-as-a-phenomenon-of-the-ukrainian-ornamental-folk-art-00893>)

**Technique** — Painters work freehand without a preliminary outline. A fine brush draws the stems. [5](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CP%5CE%5CPetrykivkapainting.htm>) [1](<https://ich.unesco.org/en/RL/petrykivka-decorative-painting-as-a-phenomenon-of-the-ukrainian-ornamental-folk-art-00893>)

**Use** — Painters decorated whitewashed house walls with flowers and berries. [1](<https://ich.unesco.org/en/RL/petrykivka-decorative-painting-as-a-phenomenon-of-the-ukrainian-ornamental-folk-art-00893>) [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%B5%D1%82%D1%80%D0%B8%D0%BA%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%80%D0%BE%D0%B7%D0%BF%D0%B8%D1%81>)

**Colours** — The 1913 copies show red and yellow flowers against a light ground. [6](<https://petrykivka.org/exhibitions/evenbakh-petrykivka-1913/>)

**Our composition** — pairs along an axis or a central medallion and border. [1](<https://ich.unesco.org/en/RL/petrykivka-decorative-painting-as-a-phenomenon-of-the-ukrainian-ornamental-folk-art-00893>) [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%B5%D1%82%D1%80%D0%B8%D0%BA%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%80%D0%BE%D0%B7%D0%BF%D0%B8%D1%81>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/petrykivka/motifs/01.json) — **Kucheriavka (curly flower)** — An invented flower; the name means "curly one". [1](<https://ich.unesco.org/en/RL/petrykivka-decorative-painting-as-a-phenomenon-of-the-ukrainian-ornamental-folk-art-00893>) [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%B5%D1%82%D1%80%D0%B8%D0%BA%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%80%D0%BE%D0%B7%D0%BF%D0%B8%D1%81>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/petrykivka/motifs/02.json) — **Tsybulka (little onion)** — An invented flower that does not grow in nature; the name means "little onion". [1](<https://ich.unesco.org/en/RL/petrykivka-decorative-painting-as-a-phenomenon-of-the-ukrainian-ornamental-folk-art-00893>) [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%B5%D1%82%D1%80%D0%B8%D0%BA%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%80%D0%BE%D0%B7%D0%BF%D0%B8%D1%81>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/petrykivka/motifs/03.json) — **Paporot (fern)** — A long feathery leaf, close to an acanthus leaf. [1](<https://ich.unesco.org/en/RL/petrykivka-decorative-painting-as-a-phenomenon-of-the-ukrainian-ornamental-folk-art-00893>) [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%B5%D1%82%D1%80%D0%B8%D0%BA%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%80%D0%BE%D0%B7%D0%BF%D0%B8%D1%81>)
- [04 · interpretation](../src/ManagedCode.Vizerunok/patterns/petrykivka/motifs/04.json) — **Kalyna (guelder rose)** — Clusters of round berries. [1](<https://ich.unesco.org/en/RL/petrykivka-decorative-painting-as-a-phenomenon-of-the-ukrainian-ornamental-folk-art-00893>) [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%B5%D1%82%D1%80%D0%B8%D0%BA%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%80%D0%BE%D0%B7%D0%BF%D0%B8%D1%81>)
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/petrykivka/motifs/05.json) — Unnamed. Flower from a running border. [6](<https://petrykivka.org/exhibitions/evenbakh-petrykivka-1913/>) · Petrykivka, now Dnipropetrovsk oblast, Dnipro region, 1913 CE

### Sources

1. [Petrykivka decorative painting (UNESCO ICH)](<https://ich.unesco.org/en/RL/petrykivka-decorative-painting-as-a-phenomenon-of-the-ukrainian-ornamental-folk-art-00893>) — Heritage listing
2. [Petrykivka painting](<https://uk.wikipedia.org/wiki/%D0%9F%D0%B5%D1%82%D1%80%D0%B8%D0%BA%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%80%D0%BE%D0%B7%D0%BF%D0%B8%D1%81>) — Overview and terminology
3. [The history of Petrykivka painting in the collection of the Dnipro museum](<https://www.museum.dp.ua/uk/petrikovka/>) — The museum holds copies of wall paintings made in 1913.
4. [Petrykivka painting, Ukrainian decorative painting of the 19th–21st centuries](<https://authenticukraine.com.ua/blog/petrikivskij-rozpis>) — School opening in 1935
5. [Petrykivka painting](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CP%5CE%5CPetrykivkapainting.htm>) — School opening in 1936 and freehand brushwork
6. [Petrykivka in 1913. Drawings by Yevheniia Evenbakh](<https://petrykivka.org/exhibitions/evenbakh-petrykivka-1913/>) — Flower from a running border

<a id="krolevets"></a>

## Krolevets weaving

[`krolevets`](../src/ManagedCode.Vizerunok/patterns/krolevets/pattern.json) · Krolevets, Sumy oblast [3](<https://cnt.sumy.ua/wp-content/uploads/krolevetski-rushnyky-2018-trytoriia.pdf>) [2](<https://museum.kh.ua/doslidzhennia/publikatsii/804/>)

**Earliest evidence** — Puryha describes towels bearing the woven dates 1837 and 1841. [3](<https://cnt.sumy.ua/wp-content/uploads/krolevetski-rushnyky-2018-trytoriia.pdf>)

The 1765–1769 survey records 34 weaving households in the guild. Dated towels survive from the 1830s. [3](<https://cnt.sumy.ua/wp-content/uploads/krolevetski-rushnyky-2018-trytoriia.pdf>) The bride and her companion tied on red towels to invite wedding guests. [1](<https://uk.wikipedia.org/wiki/%D0%9A%D1%80%D0%BE%D0%BB%D0%B5%D0%B2%D0%B5%D1%86%D1%8C%D0%BA%D1%96_%D1%80%D1%83%D1%88%D0%BD%D0%B8%D0%BA%D0%B8>) [3](<https://cnt.sumy.ua/wp-content/uploads/krolevetski-rushnyky-2018-trytoriia.pdf>)

**Technique** — Woven on a hand loom with four treadles and a shuttle; the red pattern is made in the weaving itself, not embroidered on top. [1](<https://uk.wikipedia.org/wiki/%D0%9A%D1%80%D0%BE%D0%BB%D0%B5%D0%B2%D0%B5%D1%86%D1%8C%D0%BA%D1%96_%D1%80%D1%83%D1%88%D0%BD%D0%B8%D0%BA%D0%B8>) [2](<https://museum.kh.ua/doslidzhennia/publikatsii/804/>)

**Use** — Red bands run across the ends of white ceremonial towels. [1](<https://uk.wikipedia.org/wiki/%D0%9A%D1%80%D0%BE%D0%BB%D0%B5%D0%B2%D0%B5%D1%86%D1%8C%D0%BA%D1%96_%D1%80%D1%83%D1%88%D0%BD%D0%B8%D0%BA%D0%B8>) [2](<https://museum.kh.ua/doslidzhennia/publikatsii/804/>)

**Colours** — Red and white. [1](<https://uk.wikipedia.org/wiki/%D0%9A%D1%80%D0%BE%D0%BB%D0%B5%D0%B2%D0%B5%D1%86%D1%8C%D0%BA%D1%96_%D1%80%D1%83%D1%88%D0%BD%D0%B8%D0%BA%D0%B8>) [2](<https://museum.kh.ua/doslidzhennia/publikatsii/804/>)

**Our composition** — pairs along an axis or parallel bands. [3](<https://cnt.sumy.ua/wp-content/uploads/krolevetski-rushnyky-2018-trytoriia.pdf>) [4](<https://honchar.org.ua/collections/detail/1861>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/krolevets/motifs/01.json) — Unnamed. A bird with a stepped tail stands on a narrow band. [1](<https://uk.wikipedia.org/wiki/%D0%9A%D1%80%D0%BE%D0%BB%D0%B5%D0%B2%D0%B5%D1%86%D1%8C%D0%BA%D1%96_%D1%80%D1%83%D1%88%D0%BD%D0%B8%D0%BA%D0%B8>) [2](<https://museum.kh.ua/doslidzhennia/publikatsii/804/>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/krolevets/motifs/02.json) — Unnamed. A tulip opens between two leaves. [1](<https://uk.wikipedia.org/wiki/%D0%9A%D1%80%D0%BE%D0%BB%D0%B5%D0%B2%D0%B5%D1%86%D1%8C%D0%BA%D1%96_%D1%80%D1%83%D1%88%D0%BD%D0%B8%D0%BA%D0%B8>) [2](<https://museum.kh.ua/doslidzhennia/publikatsii/804/>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/krolevets/motifs/03.json) — **Romb (rhombus)** — A diamond shape, repeated in rows. [1](<https://uk.wikipedia.org/wiki/%D0%9A%D1%80%D0%BE%D0%BB%D0%B5%D0%B2%D0%B5%D1%86%D1%8C%D0%BA%D1%96_%D1%80%D1%83%D1%88%D0%BD%D0%B8%D0%BA%D0%B8>) [2](<https://museum.kh.ua/doslidzhennia/publikatsii/804/>)
- [04 · interpretation](../src/ManagedCode.Vizerunok/patterns/krolevets/motifs/04.json) — Unnamed. Zigzags run in parallel rows. [1](<https://uk.wikipedia.org/wiki/%D0%9A%D1%80%D0%BE%D0%BB%D0%B5%D0%B2%D0%B5%D1%86%D1%8C%D0%BA%D1%96_%D1%80%D1%83%D1%88%D0%BD%D0%B8%D0%BA%D0%B8>) [2](<https://museum.kh.ua/doslidzhennia/publikatsii/804/>)
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/krolevets/motifs/05.json) — Unnamed. Krolevets towel, lozenge beside paired birds. [4](<https://honchar.org.ua/collections/detail/1861>) · Krolevets, Konotop district, Sumy oblast. Museum region field gives Kyiv region, mid-19th century

### Sources

1. [Krolevets rushnyky](<https://uk.wikipedia.org/wiki/%D0%9A%D1%80%D0%BE%D0%BB%D0%B5%D0%B2%D0%B5%D1%86%D1%8C%D0%BA%D1%96_%D1%80%D1%83%D1%88%D0%BD%D0%B8%D0%BA%D0%B8>) — Overview and terminology
2. [On the scholarly attribution of the rushnyk collection of the Kharkiv Historical Museum](<https://museum.kh.ua/doslidzhennia/publikatsii/804/>) — Regional history and technique
3. [Krolevets rushnyky. History, meaning, technique](<https://cnt.sumy.ua/wp-content/uploads/krolevetski-rushnyky-2018-trytoriia.pdf>) — Edges on p. 8, guild on p. 15, dated towels on pp. 18–19, loom on p. 22
4. [Ivan Honchar Museum · KN-1424](<https://honchar.org.ua/collections/detail/1861>) — Krolevets towel, lozenge beside paired birds

<a id="kosiv"></a>

## Kosiv ceramics

[`kosiv`](../src/ManagedCode.Vizerunok/patterns/kosiv/pattern.json) · Kosiv and Pistyn in Ivano-Frankivsk oblast. The tradition also includes Kuty. [1](<https://ich.unesco.org/en/RL/tradition-of-kosiv-painted-ceramics-01456>) [3](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>)

**Earliest evidence** — The library illustrates a tile dated 1840. The Fihol collection also documents tiles from the mid-19th century. [3](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>) [4](<https://nz.lviv.ua/archiv/2012-4/18.pdf>)

The KNUKiM library illustrates a painted stove tile dated 1840. [3](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>) UNESCO inscribed the tradition in 2019. [1](<https://ich.unesco.org/en/RL/tradition-of-kosiv-painted-ceramics-01456>)

**Technique** — Local grey clay is covered with white clay, the drawing is scratched through it with a metal point, then the piece is fired, coloured with metal oxides, glazed and fired again. [1](<https://ich.unesco.org/en/RL/tradition-of-kosiv-painted-ceramics-01456>) [2](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BE%D1%81%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BC%D0%B0%D0%BB%D1%8C%D0%BE%D0%B2%D0%B0%D0%BD%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [3](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>)

**Use** — Potters outlined and coloured motifs on bowls and stove tiles. [1](<https://ich.unesco.org/en/RL/tradition-of-kosiv-painted-ceramics-01456>) [2](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BE%D1%81%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BC%D0%B0%D0%BB%D1%8C%D0%BE%D0%B2%D0%B0%D0%BD%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [3](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>)

**Colours** — Green, yellow and brown on a white or cream ground; sometimes a little blue. [1](<https://ich.unesco.org/en/RL/tradition-of-kosiv-painted-ceramics-01456>) [2](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BE%D1%81%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BC%D0%B0%D0%BB%D1%8C%D0%BE%D0%B2%D0%B0%D0%BD%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [3](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>)

**Our composition** — motifs around a centre or a central medallion and border. [1](<https://ich.unesco.org/en/RL/tradition-of-kosiv-painted-ceramics-01456>) [2](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BE%D1%81%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BC%D0%B0%D0%BB%D1%8C%D0%BE%D0%B2%D0%B0%D0%BD%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [3](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/kosiv/motifs/01.json) — Unnamed. Simple outlined flowers with leaves. [1](<https://ich.unesco.org/en/RL/tradition-of-kosiv-painted-ceramics-01456>) [2](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BE%D1%81%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BC%D0%B0%D0%BB%D1%8C%D0%BE%D0%B2%D0%B0%D0%BD%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [3](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/kosiv/motifs/02.json) — Unnamed. Simple outlined flowers with leaves. [1](<https://ich.unesco.org/en/RL/tradition-of-kosiv-painted-ceramics-01456>) [2](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BE%D1%81%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BC%D0%B0%D0%BB%D1%8C%D0%BE%D0%B2%D0%B0%D0%BD%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [3](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/kosiv/motifs/03.json) — Unnamed. Dark lines trace pairs of waves. [1](<https://ich.unesco.org/en/RL/tradition-of-kosiv-painted-ceramics-01456>) [2](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BE%D1%81%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BC%D0%B0%D0%BB%D1%8C%D0%BE%D0%B2%D0%B0%D0%BD%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [3](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>)
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/kosiv/motifs/04.json) — Unnamed. Bowl, semicircle on rim. [5](<https://honchar.org.ua/collections/detail/1938>) · Kosiv, Kosiv district, Ivano-Frankivsk oblast, Hutsul region, late 19th century
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/kosiv/motifs/05.json) — Unnamed. Bowl, three-part sprig. [6](<https://honchar.org.ua/collections/detail/2124>) · Pistyn, Kosiv district, Ivano-Frankivsk oblast, Hutsul region, second half of the 19th century

### Sources

1. [Tradition of Kosiv painted ceramics (UNESCO ICH)](<https://ich.unesco.org/en/RL/tradition-of-kosiv-painted-ceramics-01456>) — Heritage listing
2. [Kosiv painted ceramics](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BE%D1%81%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BC%D0%B0%D0%BB%D1%8C%D0%BE%D0%B2%D0%B0%D0%BD%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) — Overview and terminology
3. [Kosiv painted ceramics. Library of the Kyiv National University of Culture and Arts](<https://lib.knukim.edu.ua/proekti-biblioteki/proekt-skarbi-nacii/kosivska-malovana-keramika/>) — Local practice and terminology
4. [Stove tiles in the Fihol family collection](<https://nz.lviv.ua/archiv/2012-4/18.pdf>) — Mid-19th-century tiles
5. [Ivan Honchar Museum · KN-2279](<https://honchar.org.ua/collections/detail/1938>) — Bowl, semicircle on rim
6. [Ivan Honchar Museum · KN-2599](<https://honchar.org.ua/collections/detail/2124>) — Bowl, three-part sprig

<a id="hutsul"></a>

## Hutsul embroidery

[`hutsul`](../src/ManagedCode.Vizerunok/patterns/hutsul/pattern.json) · Hutsulshchyna [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://uk.wikipedia.org/wiki/%D0%9D%D0%B8%D0%B7%D1%8C>) [3](<https://uk.wikipedia.org/wiki/%D0%93%D1%83%D1%86%D1%83%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D0%BE%D1%80%D0%BD%D0%B0%D0%BC%D0%B5%D0%BD%D1%82>) [4](<https://kyiv.ua.museum-digital.org/object/3073>)

**Earliest evidence** — Shukhevych exhibited embroidery from the Hutsul region and Pokuttia in 1885. [6](<https://nz.lviv.ua/archiv/2025-4/9.pdf>)

Shukhevych’s embroidery samples entered the National Museum in Lviv in 1912–1918. [6](<https://nz.lviv.ua/archiv/2025-4/9.pdf>)

**Technique** — Nyz or nyzynka is worked from the reverse, usually over an odd number of threads. Other colours fill the spaces. Fine cross-stitch predominates in Kosmach. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://uk.wikipedia.org/wiki/%D0%9D%D0%B8%D0%B7%D1%8C>) [4](<https://kyiv.ua.museum-digital.org/object/3073>)

**Use** — Dense bands decorate the shoulder panels of shirts. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://uk.wikipedia.org/wiki/%D0%9D%D0%B8%D0%B7%D1%8C>) [3](<https://uk.wikipedia.org/wiki/%D0%93%D1%83%D1%86%D1%83%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D0%BE%D1%80%D0%BD%D0%B0%D0%BC%D0%B5%D0%BD%D1%82>) [4](<https://kyiv.ua.museum-digital.org/object/3073>)

**Colours** — Orange, red, yellow, black, blue and green occur together on the Kosmach example. [4](<https://kyiv.ua.museum-digital.org/object/3073>)

**Our composition** — parallel bands or a repeating field. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://uk.wikipedia.org/wiki/%D0%9D%D0%B8%D0%B7%D1%8C>) [3](<https://uk.wikipedia.org/wiki/%D0%93%D1%83%D1%86%D1%83%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D0%BE%D1%80%D0%BD%D0%B0%D0%BC%D0%B5%D0%BD%D1%82>) [4](<https://kyiv.ua.museum-digital.org/object/3073>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/hutsul/motifs/01.json) — Unnamed. Nested lozenges in our rendering. [4](<https://kyiv.ua.museum-digital.org/object/3073>) [5](<https://honchar.org.ua/collections/detail/3081>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/hutsul/motifs/02.json) — Unnamed. Our version of a counted shoulder field. [4](<https://kyiv.ua.museum-digital.org/object/3073>) [5](<https://honchar.org.ua/collections/detail/3081>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/hutsul/motifs/03.json) — Unnamed. A zigzag in our drawing. [4](<https://kyiv.ua.museum-digital.org/object/3073>) [5](<https://honchar.org.ua/collections/detail/3081>)
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/hutsul/motifs/04.json) — Unnamed. Woman’s shoulder inset, red and green pair. [7](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_444.pdf#page=14>) · Verkhovyna district, Ivano-Frankivsk oblast, Hutsul region, early 20th century
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/hutsul/motifs/05.json) — Unnamed. Woman’s shoulder inset, pale blue figure. [7](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_444.pdf#page=14>) · Verkhovyna district, Ivano-Frankivsk oblast, Hutsul region, early 20th century

### Sources

1. [Ukrainian embroidered shirts: ornaments, symbols and regional features](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) — Local practice and makers
2. [Nyz, a counted-thread stitch](<https://uk.wikipedia.org/wiki/%D0%9D%D0%B8%D0%B7%D1%8C>) — Overview and terminology
3. [Hutsul ornament](<https://uk.wikipedia.org/wiki/%D0%93%D1%83%D1%86%D1%83%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D0%BE%D1%80%D0%BD%D0%B0%D0%BC%D0%B5%D0%BD%D1%82>) — Overview and terminology
4. [Kosmach shirt, museum record (museum-digital Kyiv)](<https://kyiv.ua.museum-digital.org/object/3073>) — Objects and their decoration
5. [Women’s festive dress. Hutsul region | Ivan Honchar Museum](<https://honchar.org.ua/collections/detail/3081>) — An early twentieth-century Hutsul embroidered shirt forms part of the museum ensemble.
6. [L. Sobutska · The collection of Volodymyr Shukhevych](<https://nz.lviv.ua/archiv/2025-4/9.pdf>) — Exhibition of 1885 and museum acquisitions
7. [Ivan Honchar Museum · KN-444 · p. 14](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_444.pdf#page=14>) — Woman’s shoulder inset, red and green pair

<a id="trypillia"></a>

## Trypillia archaeological ornament

[`trypillia`](../src/ManagedCode.Vizerunok/patterns/trypillia/pattern.json) · Zalishchyky group on the Dniester, represented by Zalishchyky in Ternopil oblast [2](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf>) [4](<https://www.inst-ukr.lviv.ua/uk/publications/materials/arch/022/?id=4>)

**Earliest evidence** — Tkachuk dates the Zalishchyky group to about 4200–4000 BCE. [4](<https://www.inst-ukr.lviv.ua/uk/publications/materials/arch/022/?id=4>) [2](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf>)

The village of Trypillia in Kyiv oblast gave the culture its name. All five shapes here follow Yakovyshyna’s table 8 for the Zalishchyky group. [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CT%5CR%5CTrypilliaculture.htm>) [2](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf>) The descriptions are modern. The potters’ words are unknown. No continuity with modern folk embroidery is assumed. [2](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf>)

**Technique** — Painted pottery, traced here from published diagrams. [2](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf>)

**Use** — Curves and closed shapes recur on painted pottery. [2](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf>)

**Colours** — The plate is monochrome. The screen colours are modern choices. [2](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf>)

**Our composition** — parallel bands or motifs around a centre. [2](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf>)

### Motifs

- [01 · transcription](../src/ManagedCode.Vizerunok/patterns/trypillia/motifs/01.json) — Unnamed. Spiral with a long curved tail. [5](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf#page=11>) [4](<https://www.inst-ukr.lviv.ua/uk/publications/materials/arch/022/?id=4>) · Zalishchyky group, Upper and Middle Dniester, About 4200–4000 BCE
- [02 · transcription](../src/ManagedCode.Vizerunok/patterns/trypillia/motifs/02.json) — Unnamed. Open loop with a double contour. [5](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf#page=11>) [4](<https://www.inst-ukr.lviv.ua/uk/publications/materials/arch/022/?id=4>) · Zalishchyky group, Upper and Middle Dniester, About 4200–4000 BCE
- [03 · transcription](../src/ManagedCode.Vizerunok/patterns/trypillia/motifs/03.json) — Unnamed. S-shaped spiral. [5](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf#page=11>) [4](<https://www.inst-ukr.lviv.ua/uk/publications/materials/arch/022/?id=4>) · Zalishchyky group, Upper and Middle Dniester, About 4200–4000 BCE
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/trypillia/motifs/04.json) — Unnamed. Ring with a central spot. [5](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf#page=11>) [4](<https://www.inst-ukr.lviv.ua/uk/publications/materials/arch/022/?id=4>) · Zalishchyky group, Upper and Middle Dniester, About 4200–4000 BCE
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/trypillia/motifs/05.json) — Unnamed. Double rhombus. [5](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf#page=11>) [4](<https://www.inst-ukr.lviv.ua/uk/publications/materials/arch/022/?id=4>) · Zalishchyky group, Upper and Middle Dniester, About 4200–4000 BCE

### Sources

1. [Trypillia culture (Internet Encyclopedia of Ukraine)](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CT%5CR%5CTrypilliaculture.htm>) — Historical and regional context
2. [Painted ornament on pottery of the Zalishchyky group of Trypillia](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf>) — Regional history and technique
3. [Trypillia culture](<https://uk.wikipedia.org/wiki/%D0%A2%D1%80%D0%B8%D0%BF%D1%96%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D1%83%D0%BB%D1%8C%D1%82%D1%83%D1%80%D0%B0>) — Overview and terminology
4. [Contacts of Eneolithic cultures and their local groups](<https://www.inst-ukr.lviv.ua/uk/publications/materials/arch/022/?id=4>) — Zalishchyky group chronology
5. [Ya. Yakovyshyna · MDAPV 16 (2012) · plate 8 · II.3 · p. 133](<https://www.inst-ukr.lviv.ua/files/25/014Yakovyshyna.pdf#page=11>) — Painted vessel, plate element

<a id="podillia"></a>

## Klembivka nyz embroidery

[`podillia`](../src/ManagedCode.Vizerunok/patterns/podillia/pattern.json) · Klembivka, Yalanets, Stina and Horodkivka, Eastern Podillia, Vinnytsia oblast [3](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=8>) [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%BE%D0%B4%D1%96%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%B0%D0%BD%D0%BA%D0%B0>) [6](<https://honchar.org.ua/collections/detail/2488>)

**Earliest evidence** — The museum records use of a Klembivka wedding shirt from 1932. Its open join is distinct from nyz embroidery. [6](<https://honchar.org.ua/collections/detail/2488>)

Ukrinform attributes an account of Klembivka embroiderers preparing for the Chicago exhibition to Mykhailo Kotsiubynskyi in the early 1890s. The original article remains unconfirmed. [5](<https://www.ukrinform.ua/rubric-culture/3904533-klembivska-kvitka-edina-v-sviti-arhaicna-i-prekrasna.html>) [4](<https://files.znu.edu.ua/files/Bibliobooks/Inshi84/0064555.pdf#page=19>) The technique for the Klembivka shirt with a flower joined the national inventory on 13 October 2020. [3](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=8>)

**Technique** — The account of the Klembivka shirt on Wikipedia describes nyz, a counted stitch worked from the reverse of the cloth. [1](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BB%D0%B5%D0%BC%D0%B1%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D1%81%D0%BE%D1%80%D0%BE%D1%87%D0%BA%D0%B0>) [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%BE%D0%B4%D1%96%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%B0%D0%BD%D0%BA%D0%B0>)

**Use** — Geometric embroidery decorates the shirtfront and shoulder inset. [6](<https://honchar.org.ua/collections/detail/2488>) [3](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=8>) [5](<https://www.ukrinform.ua/rubric-culture/3904533-klembivska-kvitka-edina-v-sviti-arhaicna-i-prekrasna.html>)

**Colours** — The museum shirt combines black, red, blue and yellow. Wikipedia also describes white wedding embroidery. [6](<https://honchar.org.ua/collections/detail/2488>) [1](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BB%D0%B5%D0%BC%D0%B1%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D1%81%D0%BE%D1%80%D0%BE%D1%87%D0%BA%D0%B0>)

**Our composition** — parallel bands or a repeating field. [1](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BB%D0%B5%D0%BC%D0%B1%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D1%81%D0%BE%D1%80%D0%BE%D1%87%D0%BA%D0%B0>) [6](<https://honchar.org.ua/collections/detail/2488>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/podillia/motifs/01.json) — Unnamed. In our design a diamond has a hook on each side. [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%BE%D0%B4%D1%96%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%B0%D0%BD%D0%BA%D0%B0>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/podillia/motifs/02.json) — **Hrebintsi (little combs)** — The article on Podillia embroidery lists combs among the geometric motifs. [2](<https://uk.wikipedia.org/wiki/%D0%9F%D0%BE%D0%B4%D1%96%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%B0%D0%BD%D0%BA%D0%B0>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/podillia/motifs/03.json) — **Kvitka (flower)** — The shoulder inset bears a geometric motif called a flower. [5](<https://www.ukrinform.ua/rubric-culture/3904533-klembivska-kvitka-edina-v-sviti-arhaicna-i-prekrasna.html>) [3](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=8>) [1](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BB%D0%B5%D0%BC%D0%B1%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D1%81%D0%BE%D1%80%D0%BE%D1%87%D0%BA%D0%B0>)
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/podillia/motifs/04.json) — Unnamed. Man’s wedding shirt, central chest strip, yellow bridge. [6](<https://honchar.org.ua/collections/detail/2488>) · Klembivka, Mohyliv-Podilskyi district, Vinnytsia oblast, Podillia, first half of the 20th century
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/podillia/motifs/05.json) — Unnamed. Man’s wedding shirt, framed unit on chest. [6](<https://honchar.org.ua/collections/detail/2488>) · Klembivka, Mohyliv-Podilskyi district, Vinnytsia oblast, Eastern Podillia, first half of the 20th century

### Sources

1. [Klembivka shirt](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BB%D0%B5%D0%BC%D0%B1%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D1%81%D0%BE%D1%80%D0%BE%D1%87%D0%BA%D0%B0>) — Overview and terminology
2. [Podillia vyshyvanka](<https://uk.wikipedia.org/wiki/%D0%9F%D0%BE%D0%B4%D1%96%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%B0%D0%BD%D0%BA%D0%B0>) — Overview and terminology
3. [National list of elements of the intangible cultural heritage of Ukraine (Ministry of Culture of Ukraine, July 2024)](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=8>) — Heritage listing, p. 8 (2024)
4. [Notes on the embroiderers of Klembivka, p. 19](<https://files.znu.edu.ua/files/Bibliobooks/Inshi84/0064555.pdf#page=19>) — Published discussion of the 1892 report on Klembivka
5. [The Klembivka flower](<https://www.ukrinform.ua/rubric-culture/3904533-klembivska-kvitka-edina-v-sviti-arhaicna-i-prekrasna.html>) — Retrospective account of the Chicago exhibition
6. [Ivan Honchar Museum · KN-199](<https://honchar.org.ua/collections/detail/2488>) — Man’s wedding shirt, central chest strip, yellow bridge

<a id="ornek"></a>

## Örnek

[`ornek`](../src/ManagedCode.Vizerunok/patterns/ornek/pattern.json) · Crimea, Ukraine [1](<https://ich.unesco.org/en/RL/ornek-a-crimean-tatar-ornament-and-knowledge-about-it-01601>) [2](<https://www.ornek-crimea.com/about-ornek-en>)

**Earliest evidence** — Savchenko dates the museum group of embroidered pouches from the late 18th to the early 20th century. Pouch T-5742 is dated 1800–1900. [5](<https://doi.org/10.15407/orientw2025.02.099>) [4](<https://www.nmiu.org/exhibits/museum/landmarks/1476>)

After her return to Crimea, Zuleikha Bekirova (1913–1999) taught a first group of twelve girls. [2](<https://www.ornek-crimea.com/about-ornek-en>) UNESCO inscribed Örnek in 2021. [1](<https://ich.unesco.org/en/RL/ornek-a-crimean-tatar-ornament-and-knowledge-about-it-01601>)

**Technique** — A system of signs used in embroidery, weaving, pottery, engraving, jewellery, wood carving and painting on glass and walls; plant shapes dominate, while in weaving they become geometric. [1](<https://ich.unesco.org/en/RL/ornek-a-crimean-tatar-ornament-and-knowledge-about-it-01601>) [2](<https://www.ornek-crimea.com/about-ornek-en>)

**Use** — Makers combine signs in embroidery, weaving and pottery. [1](<https://ich.unesco.org/en/RL/ornek-a-crimean-tatar-ornament-and-knowledge-about-it-01601>) [2](<https://www.ornek-crimea.com/about-ornek-en>)

**Colours** — Colour helps distinguish the plant signs. The museum pouch has metallic embroidery on dark velvet. [1](<https://ich.unesco.org/en/RL/ornek-a-crimean-tatar-ornament-and-knowledge-about-it-01601>) [4](<https://www.nmiu.org/exhibits/museum/landmarks/1476>)

**Our composition** — pairs along an axis or a central medallion and border. [1](<https://ich.unesco.org/en/RL/ornek-a-crimean-tatar-ornament-and-knowledge-about-it-01601>) [2](<https://www.ornek-crimea.com/about-ornek-en>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/ornek/motifs/01.json) — **Tiulpan (tulip)** — A tall flower with pointed petals. It is often read as a sign of a young man. A tulip inside a rose is often read as a sign of love or marriage. [1](<https://ich.unesco.org/en/RL/ornek-a-crimean-tatar-ornament-and-knowledge-about-it-01601>) [2](<https://www.ornek-crimea.com/about-ornek-en>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/ornek/motifs/02.json) — **Troianda (rose)** — A round many-petalled flower. In Ornek it is often read as a sign of a married woman. [1](<https://ich.unesco.org/en/RL/ornek-a-crimean-tatar-ornament-and-knowledge-about-it-01601>) [2](<https://www.ornek-crimea.com/about-ornek-en>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/ornek/motifs/03.json) — **Myhdal (almond)** — An almond shape or blossom. It is often read as a sign of an unmarried girl. [1](<https://ich.unesco.org/en/RL/ornek-a-crimean-tatar-ornament-and-knowledge-about-it-01601>) [2](<https://www.ornek-crimea.com/about-ornek-en>)
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/ornek/motifs/04.json) — Unnamed. Nişan kisesi pouch, flower with dots. [4](<https://www.nmiu.org/exhibits/museum/landmarks/1476>) · Crimea, Crimean Tatar, village unspecified, 1800–1900 CE
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/ornek/motifs/05.json) — Unnamed. Nişan kisesi pouch, left radiating figure. [4](<https://www.nmiu.org/exhibits/museum/landmarks/1476>) · Crimea, Crimean Tatar, village unspecified, 1800–1900 CE

### Sources

1. [Ornek, a Crimean Tatar ornament and knowledge about it (UNESCO ICH)](<https://ich.unesco.org/en/RL/ornek-a-crimean-tatar-ornament-and-knowledge-about-it-01601>) — Heritage listing
2. [What is Ornek? (ornek-crimea.com)](<https://www.ornek-crimea.com/about-ornek-en>) — Local practice and terminology
3. [Örnek (ornament)](<https://uk.wikipedia.org/wiki/%D0%9E%D1%80%D0%BD%D0%B5%D0%BA_(%D0%BE%D1%80%D0%BD%D0%B0%D0%BC%D0%B5%D0%BD%D1%82)>) — Overview and terminology
4. [Pouch. Nişan kisesi | National Museum of the History of Ukraine](<https://www.nmiu.org/exhibits/museum/landmarks/1476>) — A velvet pouch from Crimea bears embroidered Örnek on both faces. The museum dates it to 1800–1900.
5. [O. Savchenko · The World of the Orient, 2025, no. 2](<https://doi.org/10.15407/orientw2025.02.099>) — Embroidered pouches in the National Museum

<a id="boiko"></a>

## Boiko embroidery

[`boiko`](../src/ManagedCode.Vizerunok/patterns/boiko/pattern.json) · Boiko region, spanning parts of Lviv, Ivano-Frankivsk and Zakarpattia regions [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)

**Earliest evidence** — Semchuk illustrates an early 20th-century shirt from Vytvytsia in figure 5. [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)

In the Boiko villages of the Rozhniativ and Dolyna areas, geometric designs in hand-spun grey, black, red and blue thread predominated until the 1930s. [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)

**Technique** — Stitches are laid over small pleats of gathered cloth, so the seam holds the pleats and makes the pattern at the same time; the nyzynka stitch is also common. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)

**Use** — Stitches secure pleats and leave part of the sleeve plain. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)

**Colours** — Mostly red, often with blue or black. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)

**Our composition** — parallel bands. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/boiko/motifs/01.json) — **Kryvulka (zigzag)** — A broken zigzag line, the base of most patterns on pleats. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/boiko/motifs/02.json) — **Kryvulka (zigzag)** — A broken zigzag line, the base of most patterns on pleats. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/boiko/motifs/03.json) — **Kryvulka (zigzag)** — A broken zigzag line, the base of most patterns on pleats. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)
- [04 · interpretation](../src/ManagedCode.Vizerunok/patterns/boiko/motifs/04.json) — **Kryvulka (zigzag)** — A broken zigzag line, the base of most patterns on pleats. [1](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [2](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>)
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/boiko/motifs/05.json) — Unnamed. Woman’s shirtfront, triangle at side band. [3](<https://honchar.org.ua/collections/detail/3297>) · Shchyrets, Lviv district and oblast, Boiko region per catalogue, 1930 CE

### Sources

1. [Ukrainian embroidered shirts: ornaments, symbols and regional features](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) — Local practice and makers
2. [L. Semchuk. Embroidery in the folk dress of the Rozhniativ and Dolyna areas (The Ethnology Notebooks, 2009)](<https://nz.lviv.ua/archiv/2009-5-6/25.pdf>) — Regional history and technique
3. [Ivan Honchar Museum · KN-14819](<https://honchar.org.ua/collections/detail/3297>) — Woman’s shirtfront, triangle at side band
4. [Boikos](<https://uk.wikipedia.org/wiki/%D0%91%D0%BE%D0%B9%D0%BA%D0%B8>) — Further reading

<a id="yavoriv"></a>

## Yavoriv toy painting

[`yavoriv`](../src/ManagedCode.Vizerunok/patterns/yavoriv/pattern.json) · Yavoriv and its surroundings, including Ivano-Frankove and Starychi, Lviv oblast [5](<https://nz.lviv.ua/archiv/2022-3/12.pdf>) [8](<https://www.ukrinform.ua/rubric-regions/3084735-do-avorova-po-zabavki.html>) [4](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=10>)

**Earliest evidence** — The Lviv Museum of Ethnography dates painted toys from Yavoriv to the first third of the 20th century. [5](<https://nz.lviv.ua/archiv/2022-3/12.pdf>)

A toy-making school opened in Yavoriv in 1896. [5](<https://nz.lviv.ua/archiv/2022-3/12.pdf>) In the Yavoriv area the painted willow sprig decorated chests before it appeared on toys. [1](<https://zaxid.net/yavorivska_spadshhina_zabavka_vishivka_pirig_n1586727>) [3](<https://www.radiosvoboda.org/a/yavoriv-zabavka-tradytsiya-vatykan-shopka/32737184.html>) [5](<https://nz.lviv.ua/archiv/2022-3/12.pdf>)

**Technique** — Makers shape soft wood and paint the toy by hand. [5](<https://nz.lviv.ua/archiv/2022-3/12.pdf>) [3](<https://www.radiosvoboda.org/a/yavoriv-zabavka-tradytsiya-vatykan-shopka/32737184.html>)

**Use** — Brushstrokes decorate the bodies and wheels of wooden toys. [5](<https://nz.lviv.ua/archiv/2022-3/12.pdf>) [8](<https://www.ukrinform.ua/rubric-regions/3084735-do-avorova-po-zabavki.html>) [1](<https://zaxid.net/yavorivska_spadshhina_zabavka_vishivka_pirig_n1586727>) [2](<https://uk.wikipedia.org/wiki/%D0%AF%D0%B2%D0%BE%D1%80%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B7%D0%B0%D0%B1%D0%B0%D0%B2%D0%BA%D0%B0>)

**Colours** — Red and green patterns, often on a yellow ground, with small white, brown or black details. [5](<https://nz.lviv.ua/archiv/2022-3/12.pdf>) [8](<https://www.ukrinform.ua/rubric-regions/3084735-do-avorova-po-zabavki.html>) [1](<https://zaxid.net/yavorivska_spadshhina_zabavka_vishivka_pirig_n1586727>) [2](<https://uk.wikipedia.org/wiki/%D0%AF%D0%B2%D0%BE%D1%80%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B7%D0%B0%D0%B1%D0%B0%D0%B2%D0%BA%D0%B0>)

**Our composition** — motifs around a centre or a central medallion and border. [1](<https://zaxid.net/yavorivska_spadshhina_zabavka_vishivka_pirig_n1586727>) [2](<https://uk.wikipedia.org/wiki/%D0%AF%D0%B2%D0%BE%D1%80%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B7%D0%B0%D0%B1%D0%B0%D0%B2%D0%BA%D0%B0>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/yavoriv/motifs/01.json) — **Kolko (ring)** — The ZAXID report uses this word for a ring with short strokes around its edge. [1](<https://zaxid.net/yavorivska_spadshhina_zabavka_vishivka_pirig_n1586727>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/yavoriv/motifs/02.json) — **Sonechko (little sun)** — Radio Svoboda describes little suns on the toys. [1](<https://zaxid.net/yavorivska_spadshhina_zabavka_vishivka_pirig_n1586727>) [3](<https://www.radiosvoboda.org/a/yavoriv-zabavka-tradytsiya-vatykan-shopka/32737184.html>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/yavoriv/motifs/03.json) — **Verbivka (willow twig)** — The Ukrinform interview also uses this name for the painting style. [8](<https://www.ukrinform.ua/rubric-regions/3084735-do-avorova-po-zabavki.html>) [1](<https://zaxid.net/yavorivska_spadshhina_zabavka_vishivka_pirig_n1586727>) [5](<https://nz.lviv.ua/archiv/2022-3/12.pdf>)
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/yavoriv/motifs/04.json) — Unnamed. Toy horse, row of strokes. [6](<https://nz.lviv.ua/archiv/2022-3/12.pdf#page=2>) · Yavoriv, Lviv oblast, Galicia, first third of 20th century
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/yavoriv/motifs/05.json) — Unnamed. Toy cart, two-tone strip. [7](<https://nz.lviv.ua/archiv/2022-3/12.pdf#page=5>) · Yavoriv, Lviv oblast, Galicia, late 1950s

### Sources

1. [Yavoriv heritage: folk painting, toy, embroidery, pie](<https://zaxid.net/yavorivska_spadshhina_zabavka_vishivka_pirig_n1586727>) — Local practice and makers
2. [Yavoriv toy](<https://uk.wikipedia.org/wiki/%D0%AF%D0%B2%D0%BE%D1%80%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B7%D0%B0%D0%B1%D0%B0%D0%B2%D0%BA%D0%B0>) — Overview and terminology
3. [The Yavoriv toy: a tradition known around the world (Radio Svoboda)](<https://www.radiosvoboda.org/a/yavoriv-zabavka-tradytsiya-vatykan-shopka/32737184.html>) — Local practice and makers
4. [National list of elements of the intangible cultural heritage of Ukraine (Ministry of Culture of Ukraine, July 2024)](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=10>) — Heritage listing, p. 10 (2024)
5. [L. Herus · The Yavoriv toy](<https://nz.lviv.ua/archiv/2022-3/12.pdf>) — Painted horse and cart, figs. 1–2. School history.
6. [Museum of Ethnography and Crafts, Lviv · L. Herus (2022) · fig. 1 · p. 609](<https://nz.lviv.ua/archiv/2022-3/12.pdf#page=2>) — Toy horse, row of strokes
7. [Museum of Ethnography and Crafts, Lviv · L. Herus (2022) · fig. 6 · p. 612](<https://nz.lviv.ua/archiv/2022-3/12.pdf#page=5>) — Toy cart, two-tone strip
8. [To Yavoriv for toys](<https://www.ukrinform.ua/rubric-regions/3084735-do-avorova-po-zabavki.html>) — Ukrinform interview on the willow painting style and colours

<a id="volyn"></a>

## Volyn embroidery

[`volyn`](../src/ManagedCode.Vizerunok/patterns/volyn/pattern.json) · Volyn and Rivne oblasts, including Kysylyn, the Hoshcha and Zdolbuniv areas and Tuchyn [1](<https://eprints.oa.edu.ua/id/eprint/2921/1/Bendiuk%20Nataliia.pdf>) [3](<https://uk.wikipedia.org/wiki/%D0%92%D0%BE%D0%BB%D0%B8%D0%BD%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%81%D1%82%D1%80%D1%96%D0%B9>) [4](<https://honchar.org.ua/collections/detail/3215>)

**Earliest evidence** — The museum dates the embroidered man’s shirt from Kysylyn to 1865. [4](<https://honchar.org.ua/collections/detail/3215>)

The eight-pointed star is called zvizda or vitriak. Nataliia Bendiuk illustrates it on a late 19th-century woman’s shirt from the Hoshcha area and a man’s cuff from the Zdolbuniv area dated 1912. [1](<https://eprints.oa.edu.ua/id/eprint/2921/1/Bendiuk%20Nataliia.pdf>)

**Technique** — Weaving and counted running and filling stitches decorated shirts. Cross-stitch spread around the turn of the 20th century. Men’s shirts often have satin stitch. [3](<https://uk.wikipedia.org/wiki/%D0%92%D0%BE%D0%BB%D0%B8%D0%BD%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%81%D1%82%D1%80%D1%96%D0%B9>) [2](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) [4](<https://honchar.org.ua/collections/detail/3215>)

**Use** — Women embroidered stars on shirts, including the cuffs. [1](<https://eprints.oa.edu.ua/id/eprint/2921/1/Bendiuk%20Nataliia.pdf>)

**Colours** — Mainly red, often with black. [1](<https://eprints.oa.edu.ua/id/eprint/2921/1/Bendiuk%20Nataliia.pdf>) [4](<https://honchar.org.ua/collections/detail/3215>)

**Our composition** — parallel bands or a repeating field. [1](<https://eprints.oa.edu.ua/id/eprint/2921/1/Bendiuk%20Nataliia.pdf>) [4](<https://honchar.org.ua/collections/detail/3215>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/volyn/motifs/01.json) — **Volynska zvizda, the Volyn star** — An eight-pointed star, also called "vitriak" (windmill). [1](<https://eprints.oa.edu.ua/id/eprint/2921/1/Bendiuk%20Nataliia.pdf>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/volyn/motifs/02.json) — **Rozha (eight-petalled flower)** — A flower with eight petals. [1](<https://eprints.oa.edu.ua/id/eprint/2921/1/Bendiuk%20Nataliia.pdf>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/volyn/motifs/03.json) — **Romb (rhombus)** — A diamond, alone or in rows. [1](<https://eprints.oa.edu.ua/id/eprint/2921/1/Bendiuk%20Nataliia.pdf>)
- [04 · interpretation](../src/ManagedCode.Vizerunok/patterns/volyn/motifs/04.json) — **Volynska zvizda, the Volyn star** — An eight-pointed star, also called "vitriak" (windmill). [1](<https://eprints.oa.edu.ua/id/eprint/2921/1/Bendiuk%20Nataliia.pdf>)
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/volyn/motifs/05.json) — Unnamed. Man’s shirt, red figure on the chest. [4](<https://honchar.org.ua/collections/detail/3215>) · Kysylyn, Volodymyr district, Volyn oblast, Volyn, 1865 CE

### Sources

1. [N. Bendiuk. Flower symbolism in the decorative and applied art of Volyn (Ostroh Local History Collection)](<https://eprints.oa.edu.ua/id/eprint/2921/1/Bendiuk%20Nataliia.pdf>) — The star on the Hoshcha shirt and the 1912 cuff
2. [Ukrainian embroidered shirts: ornaments, symbols and regional features](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) — Local practice and makers
3. [Volyn folk dress](<https://uk.wikipedia.org/wiki/%D0%92%D0%BE%D0%BB%D0%B8%D0%BD%D1%81%D1%8C%D0%BA%D0%B8%D0%B9_%D1%81%D1%82%D1%80%D1%96%D0%B9>) — Overview and terminology
4. [Ivan Honchar Museum · KN-6560](<https://honchar.org.ua/collections/detail/3215>) — Man’s shirt, red figure on the chest

<a id="borshchiv"></a>

## Borshchiv embroidery

[`borshchiv`](../src/ManagedCode.Vizerunok/patterns/borshchiv/pattern.json) · Borshchiv area, Ternopil region [7](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=7>) [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=15>) [1](<https://uk.wikipedia.org/wiki/%D0%91%D0%BE%D1%80%D1%89%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>) [2](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>)

**Earliest evidence** — Radio Svoboda reports a late 19th-century shirt from Horoshova in the Borshchiv museum. The Honchar catalogue documents an early 20th-century example from Lanivtsi. [3](<https://www.radiosvoboda.org/a/festyval-borshchivska-vyshyvanka/29481976.html>) [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=15>)

The Borshchiv museum collection includes a late 19th-century shirt from Horoshova, according to Radio Svoboda. [3](<https://www.radiosvoboda.org/a/festyval-borshchivska-vyshyvanka/29481976.html>)

**Technique** — The Ternopil museum describes dense wool embroidery and the raised stitch verkhoplut. [6](<https://www.ukrinform.ua/rubric-regions/3300122-istoria-visivanki-koli-corne-ne-tilki-zurba.html>) [2](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>)

**Use** — Museum staff describe sleeves densely embroidered in dark wool. [6](<https://www.ukrinform.ua/rubric-regions/3300122-istoria-visivanki-koli-corne-ne-tilki-zurba.html>)

**Colours** — Black predominates on many shirts. Accents include cherry red, brown, blue, violet and yellow. [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=15>) [6](<https://www.ukrinform.ua/rubric-regions/3300122-istoria-visivanki-koli-corne-ne-tilki-zurba.html>) [1](<https://uk.wikipedia.org/wiki/%D0%91%D0%BE%D1%80%D1%89%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>) [2](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>)

**Our composition** — parallel bands. [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=15>) [5](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=18>) [6](<https://www.ukrinform.ua/rubric-regions/3300122-istoria-visivanki-koli-corne-ne-tilki-zurba.html>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/borshchiv/motifs/01.json) — Unnamed. Our arrangement of diamonds in contrasting colours. [6](<https://www.ukrinform.ua/rubric-regions/3300122-istoria-visivanki-koli-corne-ne-tilki-zurba.html>) [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=15>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/borshchiv/motifs/02.json) — Unnamed. The Ternopil museum describes multicoloured plant ornament on shirts from Kryvche. [6](<https://www.ukrinform.ua/rubric-regions/3300122-istoria-visivanki-koli-corne-ne-tilki-zurba.html>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/borshchiv/motifs/03.json) — Unnamed. Our arrangement of diamonds in contrasting colours. [6](<https://www.ukrinform.ua/rubric-regions/3300122-istoria-visivanki-koli-corne-ne-tilki-zurba.html>) [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=15>)
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/borshchiv/motifs/04.json) — Unnamed. Man’s lower sleeve, purple figure. [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=15>) · Lanivtsi, Chortkiv district (formerly Borshchiv), Ternopil oblast, Podillia, early 20th century
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/borshchiv/motifs/05.json) — Unnamed. Blue unit on the shirtfront. [5](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=18>) · Lanivtsi, Chortkiv district (formerly Borshchiv), Ternopil oblast, Podillia, early 20th century

### Sources

1. [Borshchiv embroidery](<https://uk.wikipedia.org/wiki/%D0%91%D0%BE%D1%80%D1%89%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>) — Overview and terminology
2. [Ukrainian embroidered shirts: ornaments, symbols and regional features](<https://zaxid.net/ukrayinski_vishivanki_ornamenti_davni_simvoli_za_regionami_n1563641>) — Local practice and makers
3. [The Borshchiv vyshyvanka · Radio Svoboda](<https://www.radiosvoboda.org/a/festyval-borshchivska-vyshyvanka/29481976.html>) — Museum collection, Horoshova shirt
4. [Ivan Honchar Museum · KN-10417 · p. 15](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=15>) — Man’s lower sleeve, purple figure
5. [Ivan Honchar Museum · KN-10417 · p. 18](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_10417.pdf#page=18>) — Blue unit on the shirtfront
6. [The story of the vyshyvanka. When black means more than sorrow](<https://www.ukrinform.ua/rubric-regions/3300122-istoria-visivanki-koli-corne-ne-tilki-zurba.html>) — Ukrinform interviews Ternopil museum staff about shirts from Kryvche and black wool
7. [National list of intangible cultural heritage · no. 024](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=7>) — Borshchiv communities, entry 024, p. 7 (2024)

<a id="opishnia"></a>

## Opishnia ceramics

[`opishnia`](../src/ManagedCode.Vizerunok/patterns/opishnia/pattern.json) · Opishnia, Poltava oblast [3](<https://honchar.org.ua/collections/detail/2086>) [4](<https://honchar.org.ua/collections/detail/1534>)

**Earliest evidence** — A museum bowl from Opishnia dates to the late nineteenth or early twentieth century. [3](<https://honchar.org.ua/collections/detail/2086>)

The museum preserves painted bowls from Opishnia. The scroll here follows the band on KN-15556. [3](<https://honchar.org.ua/collections/detail/2086>) [4](<https://honchar.org.ua/collections/detail/1534>)

**Technique** — The Honchar Museum identifies slip painting on the bowls. [3](<https://honchar.org.ua/collections/detail/2086>) [4](<https://honchar.org.ua/collections/detail/1534>)

**Use** — Coloured slip forms patterns inside bowls. [3](<https://honchar.org.ua/collections/detail/2086>) [4](<https://honchar.org.ua/collections/detail/1534>) [1](<https://uk.wikipedia.org/wiki/%D0%9E%D0%BF%D1%96%D1%88%D0%BD%D1%8F%D0%BD%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [2](<https://en.wikipedia.org/wiki/Opishnia_decorative_ceramics>)

**Colours** — The Wikipedia overview describes yellow ornament on red-brown, white or green grounds. The colours here are screen approximations. [1](<https://uk.wikipedia.org/wiki/%D0%9E%D0%BF%D1%96%D1%88%D0%BD%D1%8F%D0%BD%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [2](<https://en.wikipedia.org/wiki/Opishnia_decorative_ceramics>)

**Our composition** — motifs around a centre or a central medallion and border. [3](<https://honchar.org.ua/collections/detail/2086>) [4](<https://honchar.org.ua/collections/detail/1534>)

### Motifs

- [01 · transcription](../src/ManagedCode.Vizerunok/patterns/opishnia/motifs/01.json) — Unnamed. Bowl, central flower. [5](<https://honchar.org.ua/collections/detail/2264>) · Opishnia, Poltava district and oblast, Poltava region, late 19th to early 20th century
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/opishnia/motifs/02.json) — Unnamed. A cluster of berries in our version of the plant ornament described on Wikipedia. [1](<https://uk.wikipedia.org/wiki/%D0%9E%D0%BF%D1%96%D1%88%D0%BD%D1%8F%D0%BD%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [2](<https://en.wikipedia.org/wiki/Opishnia_decorative_ceramics>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/opishnia/motifs/03.json) — Unnamed. Our drawing follows the circular bands inside the bowl. [3](<https://honchar.org.ua/collections/detail/2086>) [4](<https://honchar.org.ua/collections/detail/1534>)
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/opishnia/motifs/04.json) — Unnamed. Bowl, loop with leaf. [3](<https://honchar.org.ua/collections/detail/2086>) · Opishnia, Poltava district and oblast, Poltava region, late 19th to early 20th century
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/opishnia/motifs/05.json) — Unnamed. Bowl, scroll along band. [4](<https://honchar.org.ua/collections/detail/1534>) · Opishnia, Poltava district and oblast, Poltava region, early 20th century

### Sources

1. [Opishnia ceramics](<https://uk.wikipedia.org/wiki/%D0%9E%D0%BF%D1%96%D1%88%D0%BD%D1%8F%D0%BD%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) — Overview and terminology
2. [Opishnia decorative ceramics](<https://en.wikipedia.org/wiki/Opishnia_decorative_ceramics>) — Overview and terminology
3. [Bowl | Ivan Honchar Museum](<https://honchar.org.ua/collections/detail/2086>) — A museum bowl from Opishnia dates to the late nineteenth or early twentieth century.
4. [Ivan Honchar Museum · KN-15556](<https://honchar.org.ua/collections/detail/1534>) — Bowl, scroll along band
5. [Ivan Honchar Museum · KN-2281](<https://honchar.org.ua/collections/detail/2264>) — Bowl, central flower

<a id="polissia"></a>

## Polissia embroidery

[`polissia`](../src/ManagedCode.Vizerunok/patterns/polissia/pattern.json) · Polissia: the north of Rivne, Volyn, Zhytomyr and Kyiv oblasts (example: Sarny, Rivne oblast) [2](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>) [1](<https://uk.wikipedia.org/wiki/%D0%97%D0%B0%D0%B2%D0%BE%D0%BB%D1%96%D0%BA%D0%B0%D0%BD%D0%BD%D1%8F>) [3](<https://honchar.org.ua/to-learn/sorochka-cholovicha-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-v-zirochky-1-1-1-1-i163>)

**Earliest evidence** — A shirt from Hlynne dates to the late nineteenth century. [3](<https://honchar.org.ua/to-learn/sorochka-cholovicha-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-v-zirochky-1-1-1-1-i163>)

Counted stitches give the cloth a woven appearance. [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_16415.pdf#page=9>) [2](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>)

**Technique** — In zavolikannia, the embroiderer counts the threads of the linen and draws a red thread through them with a needle. [2](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>) [1](<https://uk.wikipedia.org/wiki/%D0%97%D0%B0%D0%B2%D0%BE%D0%BB%D1%96%D0%BA%D0%B0%D0%BD%D0%BD%D1%8F>) [3](<https://honchar.org.ua/to-learn/sorochka-cholovicha-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-v-zirochky-1-1-1-1-i163>)

**Use** — Rows of counted stitches form bands on shirts. [2](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>) [1](<https://uk.wikipedia.org/wiki/%D0%97%D0%B0%D0%B2%D0%BE%D0%BB%D1%96%D0%BA%D0%B0%D0%BD%D0%BD%D1%8F>) [3](<https://honchar.org.ua/to-learn/sorochka-cholovicha-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-v-zirochky-1-1-1-1-i163>)

**Colours** — Red on white, sometimes with a thin black or blue stripe. [2](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>) [1](<https://uk.wikipedia.org/wiki/%D0%97%D0%B0%D0%B2%D0%BE%D0%BB%D1%96%D0%BA%D0%B0%D0%BD%D0%BD%D1%8F>) [3](<https://honchar.org.ua/to-learn/sorochka-cholovicha-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-v-zirochky-1-1-1-1-i163>)

**Our composition** — parallel bands or a repeating field. [2](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>) [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_16415.pdf#page=9>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/polissia/motifs/01.json) — Unnamed. Diamonds, single or one inside another. [2](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>) [3](<https://honchar.org.ua/to-learn/sorochka-cholovicha-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-v-zirochky-1-1-1-1-i163>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/polissia/motifs/02.json) — Unnamed. Diamonds, single or one inside another. [2](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>) [3](<https://honchar.org.ua/to-learn/sorochka-cholovicha-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-v-zirochky-1-1-1-1-i163>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/polissia/motifs/03.json) — Unnamed. Diamonds, single or one inside another. [2](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>) [3](<https://honchar.org.ua/to-learn/sorochka-cholovicha-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-v-zirochky-1-1-1-1-i163>)
- [04 · interpretation](../src/ManagedCode.Vizerunok/patterns/polissia/motifs/04.json) — Unnamed. Diamonds, single or one inside another. [2](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>) [3](<https://honchar.org.ua/to-learn/sorochka-cholovicha-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-v-zirochky-1-1-1-1-i163>)
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/polissia/motifs/05.json) — Unnamed. Woman’s shirt, upper shoulder figure. [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_16415.pdf#page=9>) · Kysorychi, Sarny district, Rivne oblast, Western Polissia, first half of the 20th century

### Sources

1. [Zavolikannia, a woven-in stitch (Wikipedia)](<https://uk.wikipedia.org/wiki/%D0%97%D0%B0%D0%B2%D0%BE%D0%BB%D1%96%D0%BA%D0%B0%D0%BD%D0%BD%D1%8F>) — Overview and terminology
2. [Volyn Museum Herald, p. 274](<https://www.istvolyn.info/storage/uploads/dtKcx59AKM4dvGRXfcsQejXUSuDemke7gN7BjybR.pdf#page=274>) — History and examples
3. [Rivne oblast, Sarny district. Late 19th century | Ivan Honchar Museum](<https://honchar.org.ua/to-learn/sorochka-cholovicha-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-v-zirochky-1-1-1-1-i163>) — A shirt from Hlynne dates to the late nineteenth century.
4. [Ivan Honchar Museum · KN-16415 · p. 9](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_16415.pdf#page=9>) — Woman’s shirt, upper shoulder figure

<a id="vytynanka"></a>

## Vytynanka paper cutting

[`vytynanka`](../src/ManagedCode.Vizerunok/patterns/vytynanka/pattern.json) · Across Ukraine. Podillia became a leading centre in the 1920s and 1930s. [4](<https://esu.com.ua/article-34221>) [1](<https://uk.wikipedia.org/wiki/%D0%92%D0%B8%D1%82%D0%B8%D0%BD%D0%B0%D0%BD%D0%BA%D0%B0>)

**Earliest evidence** — Paper cutouts from western Podillia were shown in Ternopil in 1887. [3](<https://vocnt.org.ua/statti/vitinanka_kosakivskiy>)

Village families decorated their homes with paper cutouts in the 19th century. [4](<https://esu.com.ua/article-34221>) [3](<https://vocnt.org.ua/statti/vitinanka_kosakivskiy>) Shukhevych exhibited cutouts in Kolomyia in 1912. The National Museum in Lviv preserves examples from the Buchach area. [5](<https://nz.lviv.ua/archiv/2025-4/9.pdf>) [4](<https://esu.com.ua/article-34221>)

**Technique** — Paper is folded in two, four or eight and cut with scissors or a knife, so the pattern comes out symmetrical when it is opened. [4](<https://esu.com.ua/article-34221>) [2](<https://api.sopw.openform.pl/open/journal_article_files/019cd966-0146-7158-9c41-e703840ceb30/download>)

**Use** — Paper cutouts brightened walls, windows, beams and stoves. [4](<https://esu.com.ua/article-34221>) [2](<https://api.sopw.openform.pl/open/journal_article_files/019cd966-0146-7158-9c41-e703840ceb30/download>)

**Colours** — Cutouts may be monochrome or combine several colours of paper. [4](<https://esu.com.ua/article-34221>) [2](<https://api.sopw.openform.pl/open/journal_article_files/019cd966-0146-7158-9c41-e703840ceb30/download>)

**Our composition** — pairs along an axis. [4](<https://esu.com.ua/article-34221>) [2](<https://api.sopw.openform.pl/open/journal_article_files/019cd966-0146-7158-9c41-e703840ceb30/download>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/vytynanka/motifs/01.json) — **Ptashky (birds)** — Birds, alone or on the branches of a tree. [4](<https://esu.com.ua/article-34221>) [2](<https://api.sopw.openform.pl/open/journal_article_files/019cd966-0146-7158-9c41-e703840ceb30/download>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/vytynanka/motifs/02.json) — **Derevo (tree)** — A plant built round a vertical line, often with birds on the branches. [4](<https://esu.com.ua/article-34221>) [2](<https://api.sopw.openform.pl/open/journal_article_files/019cd966-0146-7158-9c41-e703840ceb30/download>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/vytynanka/motifs/03.json) — **Rozetka (rosette)** — A round openwork star or flower. [4](<https://esu.com.ua/article-34221>) [2](<https://api.sopw.openform.pl/open/journal_article_files/019cd966-0146-7158-9c41-e703840ceb30/download>)
- [04 · interpretation](../src/ManagedCode.Vizerunok/patterns/vytynanka/motifs/04.json) — **Vazon (potted plant)** — A vessel and stem cut along the fold. [4](<https://esu.com.ua/article-34221>) [2](<https://api.sopw.openform.pl/open/journal_article_files/019cd966-0146-7158-9c41-e703840ceb30/download>)
- [05 · interpretation](../src/ManagedCode.Vizerunok/patterns/vytynanka/motifs/05.json) — **Strichka (strip)** — Our folded strip repeats one cut along the edge. [4](<https://esu.com.ua/article-34221>) [2](<https://api.sopw.openform.pl/open/journal_article_files/019cd966-0146-7158-9c41-e703840ceb30/download>)

### Sources

1. [Vytynanka](<https://uk.wikipedia.org/wiki/%D0%92%D0%B8%D1%82%D0%B8%D0%BD%D0%B0%D0%BD%D0%BA%D0%B0>) — Overview and terminology
2. [Z. Kosytska. Petrykivka, an old centre of vytynanka in Ukraine (Studia Ucrainica Varsoviensia 9)](<https://api.sopw.openform.pl/open/journal_article_files/019cd966-0146-7158-9c41-e703840ceb30/download>) — Regional history and technique
3. [From the history of the Podillia vytynanka](<https://vocnt.org.ua/statti/vitinanka_kosakivskiy>) — Paper cutouts from western Podillia were shown in Ternopil in 1887.
4. [Vytynanka · Encyclopedia of Modern Ukraine](<https://esu.com.ua/article-34221>) — Domestic cut paper and regional centres
5. [L. Sobutska · The collection of Volodymyr Shukhevych](<https://nz.lviv.ua/archiv/2025-4/9.pdf>) — Cut paper at the 1912 exhibition and in Lviv collections

<a id="chernihiv"></a>

## Chernihiv embroidery

[`chernihiv`](../src/ManagedCode.Vizerunok/patterns/chernihiv/pattern.json) · Chernihiv region, Chernihiv oblast [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>)

**Earliest evidence** — Pyskun and Horelko describe trees on 18th- and 19th-century towels. The Baturyn shirt dates to the late 19th century. [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>) [3](<https://honchar.org.ua/to-learn/sorochka-zhinocha-dodilna-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-u-zirky-kin-i86>)

Geometric embroidery predominated on shirts before the early 20th century, when floral designs spread widely. [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>) Rushnyky already carried trees and potted plants in the 18th and 19th centuries. [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>)

**Technique** — Counted satin stitch in white thread combined with cutwork: small squares are edged with thread and the cloth inside them is cut away. [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>)

**Use** — Cutwork leaves small openings in embroidered shirts. [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>)

**Colours** — White on white is most common; the thread could have a grey, bluish or brown tint, and white was also combined with red. [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>)

**Our composition** — parallel bands or a repeating field. [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/chernihiv/motifs/01.json) — **Romb (rhombus)** — A diamond in many variants, the most popular geometric figure here. [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/chernihiv/motifs/02.json) — **Zirka (star)** — A star in a geometric band. [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/chernihiv/motifs/03.json) — **Meandr (meander)** — A line that turns at right angles again and again. [1](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>)
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/chernihiv/motifs/04.json) — Unnamed. Woman’s sleeve, upper band. [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_12105.pdf#page=9>) · Smiach, Koriukivka district, Chernihiv oblast, Eastern Polissia, early 20th century
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/chernihiv/motifs/05.json) — Unnamed. Woman’s sleeve, undulating band. [4](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_12105.pdf#page=9>) · Smiach, Koriukivka district, Chernihiv oblast, Eastern Polissia, early 20th century

### Sources

1. [Pyskun, Horelko. Artistic and stylistic features of traditional embroidery of the Chernihiv region (2021)](<https://epub.chnpu.edu.ua/jspui/bitstream/123456789/11835/1/%d0%9f%d0%b8%d1%81%d0%ba%d1%83%d0%bd_%d0%a5%d1%83%d0%b4%d0%be%d0%b6%d0%bd%d1%8c%d0%be-%d1%81%d1%82%d0%b8%d0%bb%d1%96%d1%81%d1%82%d0%b8%d1%87%d0%bd%d1%96%20%d0%be%d1%81%d0%be%d0%b1%d0%bb%d0%b8%d0%b2%d0%be%d1%81%d1%82%d1%96.pdf>) — Regional history and technique
2. [Vyrizuvannia, a cutwork technique (Wikipedia)](<https://uk.wikipedia.org/wiki/%D0%92%D0%B8%D1%80%D1%96%D0%B7%D1%83%D0%B2%D0%B0%D0%BD%D0%BD%D1%8F>) — Overview and terminology
3. [Chernihiv oblast, Nizhyn district. Late 19th century | Ivan Honchar Museum](<https://honchar.org.ua/to-learn/sorochka-zhinocha-dodilna-vyshyta-chervonymy-ta-chornymy-nytkamy-ornament-geometrychnyj-u-zirky-kin-i86>) — A shirt from Baturyn dates to the end of the nineteenth century.
4. [Ivan Honchar Museum · KN-12105 · p. 9](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_12105.pdf#page=9>) — Woman’s sleeve, upper band

<a id="poltava"></a>

## Poltava embroidery

[`poltava`](../src/ManagedCode.Vizerunok/patterns/poltava/pattern.json) · Poltava oblast, with a workshop in Reshetylivka [4](<https://honchar.org.ua/collections/detail/3195>) [5](<https://nibu.kyiv.ua/exhibitions/646/>)

**Earliest evidence** — The museum records white thread on a Poltava shirt from the first half of the twentieth century. [4](<https://honchar.org.ua/collections/detail/3195>)

The library dates the Reshetylivka workshop to 1905. The historic shirt cited here documents the wider Poltava region. [5](<https://nibu.kyiv.ua/exhibitions/646/>) [4](<https://honchar.org.ua/collections/detail/3195>) Reshetylivka whitework joined the national inventory in 2017. [3](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=3>)

**Technique** — White thread on white cloth, with five to seven techniques in one piece: satin stitch, drawn-thread work, cutwork and small eyelets. [6](<https://vue.gov.ua/%D0%91%D1%96%D0%BB%D0%B8%D0%BC_%D0%BF%D0%BE_%D0%B1%D1%96%D0%BB%D0%BE%D0%BC%D1%83>) [5](<https://nibu.kyiv.ua/exhibitions/646/>)

**Use** — Raised white stitches decorate white shirts and dresses. [6](<https://vue.gov.ua/%D0%91%D1%96%D0%BB%D0%B8%D0%BC_%D0%BF%D0%BE_%D0%B1%D1%96%D0%BB%D0%BE%D0%BC%D1%83>) [5](<https://nibu.kyiv.ua/exhibitions/646/>)

**Colours** — White on white, sometimes with unbleached or ash-grey thread for contrast. [6](<https://vue.gov.ua/%D0%91%D1%96%D0%BB%D0%B8%D0%BC_%D0%BF%D0%BE_%D0%B1%D1%96%D0%BB%D0%BE%D0%BC%D1%83>) [5](<https://nibu.kyiv.ua/exhibitions/646/>)

**Our composition** — parallel bands or pairs along an axis. [6](<https://vue.gov.ua/%D0%91%D1%96%D0%BB%D0%B8%D0%BC_%D0%BF%D0%BE_%D0%B1%D1%96%D0%BB%D0%BE%D0%BC%D1%83>) [5](<https://nibu.kyiv.ua/exhibitions/646/>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/poltava/motifs/01.json) — **Barvinok (periwinkle)** — A stylised periwinkle. [1](<https://uk.wikipedia.org/wiki/%D0%A0%D0%B5%D1%88%D0%B5%D1%82%D0%B8%D0%BB%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>) [2](<https://web.archive.org/web/20240913114540/http://pednauki.pnpu.edu.ua/article/download/289406/282963/668010>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/poltava/motifs/02.json) — **Lamane derevo (broken tree)** — A branch whose stem bends at angles. [1](<https://uk.wikipedia.org/wiki/%D0%A0%D0%B5%D1%88%D0%B5%D1%82%D0%B8%D0%BB%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>) [2](<https://web.archive.org/web/20240913114540/http://pednauki.pnpu.edu.ua/article/download/289406/282963/668010>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/poltava/motifs/03.json) — Unnamed. A small star nestles inside a larger one. [1](<https://uk.wikipedia.org/wiki/%D0%A0%D0%B5%D1%88%D0%B5%D1%82%D0%B8%D0%BB%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>) [2](<https://web.archive.org/web/20240913114540/http://pednauki.pnpu.edu.ua/article/download/289406/282963/668010>)
- [04 · interpretation](../src/ManagedCode.Vizerunok/patterns/poltava/motifs/04.json) — **Romb (rhombus)** — Our diamond encloses a cross. [6](<https://vue.gov.ua/%D0%91%D1%96%D0%BB%D0%B8%D0%BC_%D0%BF%D0%BE_%D0%B1%D1%96%D0%BB%D0%BE%D0%BC%D1%83>)
- [05 · interpretation](../src/ManagedCode.Vizerunok/patterns/poltava/motifs/05.json) — **Skisnyi khrest (diagonal cross)** — Our version of a diagonal cross in a square. [6](<https://vue.gov.ua/%D0%91%D1%96%D0%BB%D0%B8%D0%BC_%D0%BF%D0%BE_%D0%B1%D1%96%D0%BB%D0%BE%D0%BC%D1%83>)

### Sources

1. [Reshetylivka embroidery](<https://uk.wikipedia.org/wiki/%D0%A0%D0%B5%D1%88%D0%B5%D1%82%D0%B8%D0%BB%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>) — Overview and terminology
2. [M. Kondratenko, V. Tytarenko. From the history of white-on-white embroidery in the Poltava region (Pedagogical Sciences, 2023)](<https://web.archive.org/web/20240913114540/http://pednauki.pnpu.edu.ua/article/download/289406/282963/668010>) — Regional history and technique
3. [National list of elements of the intangible cultural heritage of Ukraine (Ministry of Culture of Ukraine, July 2024)](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=3>) — Heritage listing, p. 3 (2024)
4. [Embroidered women’s shirt | Ivan Honchar Museum](<https://honchar.org.ua/collections/detail/3195>) — The museum records white thread on a Poltava shirt from the first half of the twentieth century.
5. [National Historical Library of Ukraine · Reshetylivka](<https://nibu.kyiv.ua/exhibitions/646/>) — Embroidery workshop and whitework techniques
6. [White on white · Great Ukrainian Encyclopedia](<https://vue.gov.ua/%D0%91%D1%96%D0%BB%D0%B8%D0%BC_%D0%BF%D0%BE_%D0%B1%D1%96%D0%BB%D0%BE%D0%BC%D1%83>) — Stitches and geometric motifs (encyclopedia)

<a id="bubnivka"></a>

## Bubnivka ceramics

[`bubnivka`](../src/ManagedCode.Vizerunok/patterns/bubnivka/pattern.json) · Bubnivka, Haisyn raion, Vinnytsia oblast [3](<https://museum.vinnytsia.ua/exhibitions/2021/from-origin-to-present>) [1](<https://www.ukrinform.ua/rubric-culture/4088411-bubnivska-keramika-vid-remesla-do-mistectva.html>) [2](<https://uk.wikipedia.org/wiki/%D0%91%D1%83%D0%B1%D0%BD%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>)

**Earliest evidence** — The museum traces the pottery tradition to the middle of the nineteenth century. [3](<https://museum.vinnytsia.ua/exhibitions/2021/from-origin-to-present>)

Brothers Yakym and Yakiv Herasymenko made Bubnivka bowls famous far beyond the village. [5](<https://esu.com.ua/article-29186>) [1](<https://www.ukrinform.ua/rubric-culture/4088411-bubnivska-keramika-vid-remesla-do-mistectva.html>) In 1935 they worked in Kyiv. [5](<https://esu.com.ua/article-29186>) [1](<https://www.ukrinform.ua/rubric-culture/4088411-bubnivska-keramika-vid-remesla-do-mistectva.html>)

**Technique** — In the Ukrinform account the potter draws in coloured slip with a horn and quill, then pulls lines through the wet slip. [1](<https://www.ukrinform.ua/rubric-culture/4088411-bubnivska-keramika-vid-remesla-do-mistectva.html>) [4](<https://vue.gov.ua/%D0%91%D1%83%D0%B1%D0%BD%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>)

**Use** — Potters draw lines of coloured slip inside bowls. [6](<https://honchar.org.ua/collections/detail/2217>) [7](<https://honchar.org.ua/collections/detail/1898>) [1](<https://www.ukrinform.ua/rubric-culture/4088411-bubnivska-keramika-vid-remesla-do-mistectva.html>) [2](<https://uk.wikipedia.org/wiki/%D0%91%D1%83%D0%B1%D0%BD%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>)

**Colours** — Cream, green and dark brown marks on reddish clay. [4](<https://vue.gov.ua/%D0%91%D1%83%D0%B1%D0%BD%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [6](<https://honchar.org.ua/collections/detail/2217>) [7](<https://honchar.org.ua/collections/detail/1898>)

**Our composition** — motifs around a centre or a central medallion and border. [4](<https://vue.gov.ua/%D0%91%D1%83%D0%B1%D0%BD%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [6](<https://honchar.org.ua/collections/detail/2217>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/bubnivka/motifs/01.json) — Unnamed. Spaska described a flower made of dots and strokes as curly. [1](<https://www.ukrinform.ua/rubric-culture/4088411-bubnivska-keramika-vid-remesla-do-mistectva.html>) [4](<https://vue.gov.ua/%D0%91%D1%83%D0%B1%D0%BD%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/bubnivka/motifs/02.json) — **Vylohy (lyre-shaped flowers)** — A lyre-shaped flower, similar to a tulip. [4](<https://vue.gov.ua/%D0%91%D1%83%D0%B1%D0%BD%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [1](<https://www.ukrinform.ua/rubric-culture/4088411-bubnivska-keramika-vid-remesla-do-mistectva.html>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/bubnivka/motifs/03.json) — **Kosytsi (flowers)** — A recurring element of painted decoration. [4](<https://vue.gov.ua/%D0%91%D1%83%D0%B1%D0%BD%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) [1](<https://www.ukrinform.ua/rubric-culture/4088411-bubnivska-keramika-vid-remesla-do-mistectva.html>)
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/bubnivka/motifs/04.json) — Unnamed. Bowl, group of cream strokes. [6](<https://honchar.org.ua/collections/detail/2217>) · Bubnivka, Haisyn district, Vinnytsia oblast, Podillia, early 20th century
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/bubnivka/motifs/05.json) — Unnamed. Shallow bowl, green wave. [7](<https://honchar.org.ua/collections/detail/1898>) · Bubnivka, Haisyn district, Vinnytsia oblast, Podillia, early 20th century

### Sources

1. [Bubnivka ceramics: from craft to art (Ukrinform)](<https://www.ukrinform.ua/rubric-culture/4088411-bubnivska-keramika-vid-remesla-do-mistectva.html>) — Local practice and makers
2. [Bubnivka ceramics](<https://uk.wikipedia.org/wiki/%D0%91%D1%83%D0%B1%D0%BD%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) — Overview and terminology
3. [From the beginnings to the present. Vinnytsia Regional Museum of Local History](<https://museum.vinnytsia.ua/exhibitions/2021/from-origin-to-present>) — The museum traces the pottery tradition to the middle of the nineteenth century.
4. [Bubnivka ceramics · Great Ukrainian Encyclopedia](<https://vue.gov.ua/%D0%91%D1%83%D0%B1%D0%BD%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B0_%D0%BA%D0%B5%D1%80%D0%B0%D0%BC%D1%96%D0%BA%D0%B0>) — Traditional elements and painted pottery (encyclopedia)
5. [The Herasymenko family · Encyclopedia of Modern Ukraine](<https://esu.com.ua/article-29186>) — Bubnivka potters
6. [Ivan Honchar Museum · KN-25968](<https://honchar.org.ua/collections/detail/2217>) — Bowl, group of cream strokes
7. [Ivan Honchar Museum · KN-2285](<https://honchar.org.ua/collections/detail/1898>) — Shallow bowl, green wave

<a id="kylym"></a>

## Poltava floral carpets of Reshetylivka

[`kylym`](../src/ManagedCode.Vizerunok/patterns/kylym/pattern.json) · Reshetylivka, Poltava region [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>) [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>)

**Earliest evidence** — Kharkovyna records Poltava carpet TK-204 with the woven date 28 March 1799. The attribution of TK-159 to Reshetylivka around 1900 is tentative. [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>)

Reshetylivka carpets with plant motifs joined the national heritage list in 2018. [3](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=3>) [4](<https://mincult.gov.ua/wp-content/uploads/2026/10/nacz%E3%80%93onalnyy%E3%80%93-perelik-elementiv-nks_compressed.pdf#page=3>)

**Technique** — Poltava weavers use kruhliannia, a comb weaving technique, for curving plant designs. [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>) [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>)

**Use** — Weavers fill wool carpets with plant motifs. [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>) [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>)

**Colours** — Soft tones of golden yellow, grey-green, pale blue and pink in Poltava carpets. Old dyes were natural: onion skins, cochineal, oak galls, alder bark. [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>) [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>)

**Our composition** — a central medallion and border. [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>) [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/kylym/motifs/01.json) — Unnamed. A medallion grows outwards in steps. [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>) [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/kylym/motifs/02.json) — Unnamed. A stylised flower takes shape in steps. [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>) [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/kylym/motifs/03.json) — Unnamed. Stepped bands form a diamond. [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>) [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>)
- [04 · interpretation](../src/ManagedCode.Vizerunok/patterns/kylym/motifs/04.json) — **Vazon (potted plant)** — A flowering plant rises from a vase. [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>) [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>)
- [05 · interpretation](../src/ManagedCode.Vizerunok/patterns/kylym/motifs/05.json) — **Hilka (branch)** — A branch with leaves on both sides. [2](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>) [1](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>)

### Sources

1. [Kilim weaving (Internet Encyclopedia of Ukraine)](<https://www.encyclopediaofukraine.com/display.asp?linkpath=pages%5CK%5CI%5CKilimweaving.htm>) — Historical and regional context
2. [Ye. Kharkovyna. The art of carpet weaving in the Poltava region from the 18th to the early 21st century in the artistic culture of Ukraine (dissertation)](<https://svr.cnu.edu.ua/wp-content/uploads/sites/23/2021/05/%D0%A5%D0%90%D0%A0%D0%9A%D0%9E%D0%92%D0%98%D0%9D%D0%90-%D0%94%D0%98%D0%A1%D0%95%D0%A0%D0%A2%D0%90%D0%A6%D0%86%D0%AF-%D0%9D%D0%90-%D0%A1%D0%90%D0%99%D0%A2.pdf>) — Regional history and technique
3. [National list of elements of the intangible cultural heritage of Ukraine (Ministry of Culture of Ukraine, July 2024)](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=3>) — Heritage listing, p. 3 (2024)
4. [National list of elements of the intangible cultural heritage of Ukraine](<https://mincult.gov.ua/wp-content/uploads/2026/10/nacz%E3%80%93onalnyy%E3%80%93-perelik-elementiv-nks_compressed.pdf#page=3>) — Heritage listing, p. 3 (2026)
5. [Reshetylivka carpet weaving](<https://uk.wikipedia.org/wiki/%D0%A0%D0%B5%D1%88%D0%B5%D1%82%D0%B8%D0%BB%D1%96%D0%B2%D1%81%D1%8C%D0%BA%D0%B5_%D0%BA%D0%B8%D0%BB%D0%B8%D0%BC%D0%B0%D1%80%D1%81%D1%82%D0%B2%D0%BE>) — Further reading

<a id="lemko"></a>

## Lemko pysanka

[`lemko`](../src/ManagedCode.Vizerunok/patterns/lemko/pattern.json) · Historical Lemko region. The pin-drawn eggs here come from Chornoriky and Lukavytsia in present-day Poland. [3](<https://nz.lviv.ua/archiv/2024-5/24.pdf>) [5](<https://www.pysanka.org.ua/pysanka/p-001.html>) [6](<https://www.pysanka.org.ua/pysanka/p-003.html>)

**Earliest evidence** — A Lemko egg from Storozhi Velyki was made with a stylus in 1911. Pin work from Chornoriky is dated 1913. [4](<https://www.pysanka.org.ua/pysanka/p-021.html>) [5](<https://www.pysanka.org.ua/pysanka/p-001.html>) [3](<https://nz.lviv.ua/archiv/2024-5/24.pdf>)

The museum dates the Chornoriky examples to 1913 and the Lukavytsia example to 1928. [5](<https://www.pysanka.org.ua/pysanka/p-001.html>) [6](<https://www.pysanka.org.ua/pysanka/p-003.html>) [7](<https://www.pysanka.org.ua/pysanka/p-132.html>)

**Technique** — A pin draws short drops of wax before dyeing. This technique also occurs in the Boiko and Sian regions. [3](<https://nz.lviv.ua/archiv/2024-5/24.pdf>)

**Use** — A pin draws drops of wax into petals on the eggshell. [1](<https://www.ukrinform.ua/rubric-regions/2682236-lemkivska-pisanka-prosto-svidko-i-stilno.html>) [2](<https://pysanky.info/Lemko/Pysanky.html>)

**Colours** — On pin-drawn museum eggs of 1913–1928 the ground is usually onion-skin brown. Red, violet and mustard occur, black rarely. [3](<https://nz.lviv.ua/archiv/2024-5/24.pdf>) [5](<https://www.pysanka.org.ua/pysanka/p-001.html>) [6](<https://www.pysanka.org.ua/pysanka/p-003.html>)

**Our composition** — motifs around a centre. [3](<https://nz.lviv.ua/archiv/2024-5/24.pdf>) [5](<https://www.pysanka.org.ua/pysanka/p-001.html>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/lemko/motifs/01.json) — **Kvitka (flower)** — Petals made of drops round a centre. [1](<https://www.ukrinform.ua/rubric-regions/2682236-lemkivska-pisanka-prosto-svidko-i-stilno.html>) [2](<https://pysanky.info/Lemko/Pysanky.html>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/lemko/motifs/02.json) — **Sontse (sun)** — Strokes that spread from one point in all directions. [1](<https://www.ukrinform.ua/rubric-regions/2682236-lemkivska-pisanka-prosto-svidko-i-stilno.html>) [2](<https://pysanky.info/Lemko/Pysanky.html>)
- [03 · transcription](../src/ManagedCode.Vizerunok/patterns/lemko/motifs/03.json) — Unnamed. Pysanka, cross. [5](<https://www.pysanka.org.ua/pysanka/p-001.html>) · Chornoriky, Krosno county, Subcarpathian voivodeship, Poland, Lemko region, 1913 CE
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/lemko/motifs/04.json) — Unnamed. Pysanka, radiating marks. [6](<https://www.pysanka.org.ua/pysanka/p-003.html>) · Lukavytsia, Lisko county, Subcarpathian voivodeship, Poland, Lemko region, 1928 CE
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/lemko/motifs/05.json) — Unnamed. Pysanka, upper rosette. [7](<https://www.pysanka.org.ua/pysanka/p-132.html>) · Chornoriky, Krosno county, Subcarpathian voivodeship, Poland, Lemko region, 1913 CE

### Sources

1. [The Lemko pysanka: simple, quick and stylish (Ukrinform)](<https://www.ukrinform.ua/rubric-regions/2682236-lemkivska-pisanka-prosto-svidko-i-stilno.html>) — Local practice and makers
2. [Lemko pysanky (pysanky.info)](<https://pysanky.info/Lemko/Pysanky.html>) — Local practice and terminology
3. [The pysanka collection of the Museum of Ethnography and Crafts: features of the decoration](<https://nz.lviv.ua/archiv/2024-5/24.pdf>) — Lemko pin work and ground colours, pp. 11 and 18 of PDF
4. [Museum of Ethnography and Crafts, Lviv · Storozhi Velyki](<https://www.pysanka.org.ua/pysanka/p-021.html>) — Stylus work in 1911
5. [Museum of Ethnography and Crafts, Lviv · EP 59145](<https://www.pysanka.org.ua/pysanka/p-001.html>) — Pysanka, cross
6. [Museum of Ethnography and Crafts, Lviv · EP 59173](<https://www.pysanka.org.ua/pysanka/p-003.html>) — Pysanka, radiating marks
7. [Museum of Ethnography and Crafts, Lviv · EP 59157](<https://www.pysanka.org.ua/pysanka/p-132.html>) — Pysanka, upper rosette
8. [Lemko region](<https://uk.wikipedia.org/wiki/%D0%9B%D0%B5%D0%BC%D0%BA%D1%96%D0%B2%D1%89%D0%B8%D0%BD%D0%B0>) — Further reading

<a id="horodok"></a>

## Horodok stitch

[`horodok`](../src/ManagedCode.Vizerunok/patterns/horodok/pattern.json) · Horodok, Lviv oblast [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>)

**Earliest evidence** — Exhibition photographs from 1887 show rows of crescents. [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>)

Rows of "moons" can be seen on shirts in photographs from a Ternopil exhibition of 1887. [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>) Later the simpler cross-stitch pushed this embroidery out. [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>) In 2024 the national inventory recorded the revival of Horodok stitch after an interruption. [3](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=33>)

**Technique** — Not one stitch but a fixed set: chain and buttonhole stitches make openwork "ladders", and dense satin stitch makes raised shapes between them. [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>)

**Use** — Rows of embroidered crescents decorate shirts. [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>)

**Colours** — Mostly red, with white lines and a little black or blue. [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>)

**Our composition** — parallel bands. [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/horodok/motifs/01.json) — **Misiachyky (little moons)** — Round raised rosettes worked very densely. [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/horodok/motifs/02.json) — **Polovynkovi misiachyky (half moons)** — Halves of the same rosettes, set along the zigzag. [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/horodok/motifs/03.json) — **Misiachyky (little moons)** — Round raised rosettes worked very densely. [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>)
- [04 · interpretation](../src/ManagedCode.Vizerunok/patterns/horodok/motifs/04.json) — **Kryvulka (zigzag)** — A wavy or broken line, also called "vuzhyk" (little grass snake). [1](<https://nz.lviv.ua/archiv/2020-4/6.pdf>)
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/horodok/motifs/05.json) — Unnamed. Woman’s shoulder inset, small flower beside the wavy stem. [4](<https://nz.lviv.ua/archiv/2020-4/6.pdf#page=6>) · Horodok, Lviv oblast, Galicia, 19th century

### Sources

1. [Horodok as the center of folk embroidery: history, current state, development prospects](<https://nz.lviv.ua/archiv/2020-4/6.pdf>) — Regional history and technique
2. [Horodok stitch](<https://uk.wikipedia.org/wiki/%D0%93%D0%BE%D1%80%D0%BE%D0%B4%D0%BE%D1%86%D1%8C%D0%BA%D0%B8%D0%B9_%D1%88%D0%BE%D0%B2>) — Overview and terminology
3. [National list of elements of the intangible cultural heritage of Ukraine (Ministry of Culture of Ukraine, July 2024)](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=33>) — Heritage listing, p. 33 (2024)
4. [Museum of Ethnography and Crafts, Lviv · T. Kutsyr (2020) · EP 2566 · fig. 7 · p. 802](<https://nz.lviv.ua/archiv/2020-4/6.pdf#page=6>) — Woman’s shoulder inset, small flower beside the wavy stem

<a id="lizhnyk"></a>

## Lizhnyk wool weaving

[`lizhnyk`](../src/ManagedCode.Vizerunok/patterns/lizhnyk/pattern.json) · Yavoriv, Kosiv raion, Ivano-Frankivsk oblast (Hutsul region) [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) [2](<https://uk.wikipedia.org/wiki/%D0%9B%D1%96%D0%B6%D0%BD%D0%B8%D0%BA>)

**Earliest evidence** — Yavoriv weavers began making patterned blankets in the late 19th and early 20th centuries. Earlier examples had stripes. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>)

Yavoriv weavers began making patterned blankets in the late 19th and early 20th centuries. Earlier examples had stripes. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) Fulling for several hours in flowing water thickens the wool and shrinks the blanket. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) [3](<https://www.ukrinform.ua/rubric-regions/3163608-guculski-lizniki-aki-pasuut-do-zimovih-svat.html>)

**Technique** — Thick sheep's wool yarn is woven on a hand loom, then the blanket is beaten for hours by falling water in a wooden tub until it becomes dense and fluffy. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) [2](<https://uk.wikipedia.org/wiki/%D0%9B%D1%96%D0%B6%D0%BD%D0%B8%D0%BA>)

**Use** — Bands of wool form a thick blanket that could be part of a dowry. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) [2](<https://uk.wikipedia.org/wiki/%D0%9B%D1%96%D0%B6%D0%BD%D0%B8%D0%BA>)

**Colours** — Natural wool: white, grey, brown and black; patterned blankets add bright dyed colours. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) [2](<https://uk.wikipedia.org/wiki/%D0%9B%D1%96%D0%B6%D0%BD%D0%B8%D0%BA>)

**Our composition** — parallel bands or a repeating field. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) [2](<https://uk.wikipedia.org/wiki/%D0%9B%D1%96%D0%B6%D0%BD%D0%B8%D0%BA>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/lizhnyk/motifs/01.json) — **Kryvuli (zigzags)** — Wide zigzag bands in several colours. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) [2](<https://uk.wikipedia.org/wiki/%D0%9B%D1%96%D0%B6%D0%BD%D0%B8%D0%BA>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/lizhnyk/motifs/02.json) — **Kryvuli (zigzags)** — Wide zigzag bands in several colours. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) [2](<https://uk.wikipedia.org/wiki/%D0%9B%D1%96%D0%B6%D0%BD%D0%B8%D0%BA>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/lizhnyk/motifs/03.json) — **Kryvuli (zigzags)** — Wide zigzag bands in several colours. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) [2](<https://uk.wikipedia.org/wiki/%D0%9B%D1%96%D0%B6%D0%BD%D0%B8%D0%BA>)
- [04 · interpretation](../src/ManagedCode.Vizerunok/patterns/lizhnyk/motifs/04.json) — Unnamed. Two colours alternate in broad zigzag bands. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) [2](<https://uk.wikipedia.org/wiki/%D0%9B%D1%96%D0%B6%D0%BD%D0%B8%D0%BA>)
- [05 · interpretation](../src/ManagedCode.Vizerunok/patterns/lizhnyk/motifs/05.json) — **Vichka (little eyes)** — Lozenges fit one inside another. [1](<https://nz.lviv.ua/archiv/2018-5/6.pdf>)

### Sources

1. [O. Nykorak. Traditions of Ukrainian folk lizhnyk weaving in the work of present-day artists (The Ethnology Notebooks, 2018)](<https://nz.lviv.ua/archiv/2018-5/6.pdf>) — Regional history and technique
2. [Lizhnyk](<https://uk.wikipedia.org/wiki/%D0%9B%D1%96%D0%B6%D0%BD%D0%B8%D0%BA>) — Overview and terminology
3. [Hutsul lizhnyky for the winter holidays (Ukrinform)](<https://www.ukrinform.ua/rubric-regions/3163608-guculski-lizniki-aki-pasuut-do-zimovih-svat.html>) — Local practice and makers

<a id="ikanycha"></a>

## Ikanycha pysanka

[`ikanycha`](../src/ManagedCode.Vizerunok/patterns/ikanycha/pattern.json) · Greek villages around Mariupol, including Malyi Yanisol, Cherdakly and Bohatyr, Donetsk oblast [1](<https://honchar.org.ua/exhibitions/ikanycha-mariupolska-pysanka-i515>) [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>)

**Earliest evidence** — The Honchar Museum traces the practice to the late 19th century. A museum researcher reports a collection in 1904. The surviving drawings are dated 1928. [1](<https://honchar.org.ua/exhibitions/ikanycha-mariupolska-pysanka-i515>) [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>) [3](<https://static.ukrinform.com/photos/2026_04/1775051983-716.jpg>)

According to the museum researcher interviewed by Ukrinform, nearly 500 eggs were collected for the Mariupol gymnasium in 1904. Museum staff recorded designs on cards in 1928. [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>) [3](<https://static.ukrinform.com/photos/2026_04/1775051983-716.jpg>) [4](<https://static.ukrinform.com/photos/2026_04/1775051982-446.jpg>) After the loss of the Mariupol collection in 2022, Zoia Stashuk used digitised cards to reconstruct more than a hundred eggs. These drawings follow the cards directly. [1](<https://honchar.org.ua/exhibitions/ikanycha-mariupolska-pysanka-i515>) [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>) [3](<https://static.ukrinform.com/photos/2026_04/1775051983-716.jpg>) [4](<https://static.ukrinform.com/photos/2026_04/1775051982-446.jpg>)

**Technique** — Wax covers the lines that should stay white as the egg goes into successively darker dyes. [1](<https://honchar.org.ua/exhibitions/ikanycha-mariupolska-pysanka-i515>) [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>)

**Use** — Plant forms repeat around the egg. The photographs give no individual village for these details. [3](<https://static.ukrinform.com/photos/2026_04/1775051983-716.jpg>) [4](<https://static.ukrinform.com/photos/2026_04/1775051982-446.jpg>) [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>)

**Colours** — The cards show pale outlines, red and yellow against a dark ground. [3](<https://static.ukrinform.com/photos/2026_04/1775051983-716.jpg>) [4](<https://static.ukrinform.com/photos/2026_04/1775051982-446.jpg>)

**Our composition** — parallel bands or motifs around a centre. [3](<https://static.ukrinform.com/photos/2026_04/1775051983-716.jpg>) [4](<https://static.ukrinform.com/photos/2026_04/1775051982-446.jpg>)

### Motifs

- [01 · transcription](../src/ManagedCode.Vizerunok/patterns/ikanycha/motifs/01.json) — Unnamed. Egg record drawing, upper left blossom. [3](<https://static.ukrinform.com/photos/2026_04/1775051983-716.jpg>) [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>) · Greek communities of the Azov coast, Donetsk region, individual village unresolved, 1928, record card
- [02 · transcription](../src/ManagedCode.Vizerunok/patterns/ikanycha/motifs/02.json) — Unnamed. Egg record drawing, upper shoot. [4](<https://static.ukrinform.com/photos/2026_04/1775051982-446.jpg>) [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>) · Greek communities of the Azov coast, Donetsk region, individual village unresolved, 1928, record card
- [03 · transcription](../src/ManagedCode.Vizerunok/patterns/ikanycha/motifs/03.json) — Unnamed. Egg record drawing, opposed pair. [4](<https://static.ukrinform.com/photos/2026_04/1775051982-446.jpg>) [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>) · Greek communities of the Azov coast, Donetsk region, individual village unresolved, 1928, record card
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/ikanycha/motifs/04.json) — Unnamed. Opposed leaves, second card from left. [4](<https://static.ukrinform.com/photos/2026_04/1775051982-446.jpg>) [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>) · Greek communities of the Azov coast, Donetsk region, individual village unresolved, 1928, record card
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/ikanycha/motifs/05.json) — Unnamed. Lozenge between opposed flowers on the fourth card. [4](<https://static.ukrinform.com/photos/2026_04/1775051982-446.jpg>) [2](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>) · Greek communities of the Azov coast, Donetsk region, individual village unresolved, 1928, record card

### Sources

1. [Ikanycha | Mariupol Pysanka](<https://honchar.org.ua/exhibitions/ikanycha-mariupolska-pysanka-i515>) — Objects and their decoration
2. [Ikanycha, the revived pysanka of the Mariupol Greeks](<https://www.ukrinform.ua/rubric-culture/4108011-ikanica-vidrodzena-pisanka-mariupolskih-grekiv.html>) — Local practice and makers
3. [Mariupol Museum of Local History · card no. 126 · Ukrinform](<https://static.ukrinform.com/photos/2026_04/1775051983-716.jpg>) — Photograph of the 1928 sketch record
4. [Mariupol Museum of Local History · group of cards · Ukrinform](<https://static.ukrinform.com/photos/2026_04/1775051982-446.jpg>) — Photograph of the 1928 sketch record
5. [Pysanka](<https://uk.wikipedia.org/wiki/%D0%9F%D0%B8%D1%81%D0%B0%D0%BD%D0%BA%D0%B0>) — Further reading

<a id="kryvulka"></a>

## Lemko bead collar

[`kryvulka`](../src/ManagedCode.Vizerunok/patterns/kryvulka/pattern.json) · Eastern Lemko region around Komancza, now Poland. The museum in Monastyryska, Ternopil oblast, preserves examples. [4](<https://nz.lviv.ua/archiv/2024-4/26.pdf#page=3>) [2](<https://lemkovillage.org.ua/>) [3](<https://mincult.gov.ua/wp-content/uploads/2026/10/nacz%E3%80%93onalnyy%E3%80%93-perelik-elementiv-nks_compressed.pdf#page=27>)

**Earliest evidence** — At the turn of the twentieth century linen began to replace horsehair in the collars. [4](<https://nz.lviv.ua/archiv/2024-4/26.pdf#page=3>)

After deportation Lemko communities in Ternopil and Lviv oblasts kept the craft alive. [4](<https://nz.lviv.ua/archiv/2024-4/26.pdf#page=3>) [1](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>) The national inventory added the collar on 5 January 2026 as entry 119. [3](<https://mincult.gov.ua/wp-content/uploads/2026/10/nacz%E3%80%93onalnyy%E3%80%93-perelik-elementiv-nks_compressed.pdf#page=27>)

**Technique** — Small beads form a broad curved network with a narrow neckband and a decorated lower edge. [4](<https://nz.lviv.ua/archiv/2024-4/26.pdf#page=3>) [1](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>)

**Use** — Women wore the curved bead collar at the neck. [4](<https://nz.lviv.ua/archiv/2024-4/26.pdf#page=3>) [1](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>)

**Colours** — Red stands out among the multicoloured beads. [4](<https://nz.lviv.ua/archiv/2024-4/26.pdf#page=3>) [1](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>)

**Our composition** — parallel bands. [4](<https://nz.lviv.ua/archiv/2024-4/26.pdf#page=3>) [1](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/kryvulka/motifs/01.json) — Unnamed. Beads of a different colour trace diamonds. [1](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/kryvulka/motifs/02.json) — Unnamed. A broken line winds through the beadwork. [1](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/kryvulka/motifs/03.json) — Unnamed. Rows of beads form triangular points. [1](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>)
- [04 · interpretation](../src/ManagedCode.Vizerunok/patterns/kryvulka/motifs/04.json) — Unnamed. Bead loops or fringes finish the lower edge. [4](<https://nz.lviv.ua/archiv/2024-4/26.pdf#page=3>) [1](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>)
- [05 · interpretation](../src/ManagedCode.Vizerunok/patterns/kryvulka/motifs/05.json) — Unnamed. Contrasting dots pick out the rows of diamonds. [1](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>)

### Sources

1. [Department of Culture and Tourism, Ternopil Regional Military Administration. Kryvulka](<https://culture.te.gov.ua/media/uploads/%D0%BD%D0%BA%D1%81_%D0%B7_%D0%BA%D1%80%D0%B8%D0%B2%D1%83%D0%BB%D0%B5%D1%8E_%281%29.pdf#page=33>) — Local practice and terminology
2. [Museum complex “Lemko Village”](<https://lemkovillage.org.ua/>) — Objects and their decoration
3. [National list of elements of the intangible cultural heritage of Ukraine](<https://mincult.gov.ua/wp-content/uploads/2026/10/nacz%E3%80%93onalnyy%E3%80%93-perelik-elementiv-nks_compressed.pdf#page=27>) — Heritage listing, p. 27 (2026)
4. [The Lemko kryvulka (kraicha, kryza, sylianka, korolka). For the 80th anniversary of the start of the deportation… 975](<https://nz.lviv.ua/archiv/2024-4/26.pdf#page=3>) — At the turn of the twentieth century linen began to replace horsehair in the collars.
5. [Gerdan](<https://uk.wikipedia.org/wiki/%D2%90%D0%B5%D1%80%D0%B4%D0%B0%D0%BD>) — Further reading

<a id="rizba"></a>

## Hutsul wood carving

[`rizba`](../src/ManagedCode.Vizerunok/patterns/rizba/pattern.json) · Hutsul region. Yavoriv in Kosiv district was home to the Shkribliak family of carvers. [4](<https://kolomyya.org/museum/wood.htm>) [2](<https://www.kmu.gov.ua/news/vidteper-tradytsiia-hutsulskoho-khudozhnoho-derevorizblennia-sered-natsionalnoho-pereliku-elementiv-nematerialnoi-kulturnoi-spadshchyny-ukrainy>)

**Earliest evidence** — The museum records 18th-century carved wood from the Kosiv area. [4](<https://kolomyya.org/museum/wood.htm>) [3](<https://nz.lviv.ua/archiv/2018-5/13.pdf>)

To lay out a ruzha, a carver draws a circle with a compass and divides it into five, six or eight parts. [1](<https://nz.lviv.ua/archiv/2012-1/13.pdf>)

**Technique** — Carvers cut triangular notches and fill the spaces between them with close parallel strokes. [1](<https://nz.lviv.ua/archiv/2012-1/13.pdf>)

**Use** — Carvers cut geometric ornaments into wooden utensils. [1](<https://nz.lviv.ua/archiv/2012-1/13.pdf>)

**Colours** — Inlay contrasts woods of different colours. [1](<https://nz.lviv.ua/archiv/2012-1/13.pdf>) [4](<https://kolomyya.org/museum/wood.htm>)

**Our composition** — motifs around a centre. [1](<https://nz.lviv.ua/archiv/2012-1/13.pdf>) [3](<https://nz.lviv.ua/archiv/2018-5/13.pdf>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/rizba/motifs/01.json) — **Ilchaste pysmo (fine hatching)** — Short parallel cuts follow one edge of each tooth. [1](<https://nz.lviv.ua/archiv/2012-1/13.pdf>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/rizba/motifs/02.json) — **Ruzha (rosette)** — A circle divided into five, six or eight leaf-shaped rays. [1](<https://nz.lviv.ua/archiv/2012-1/13.pdf>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/rizba/motifs/03.json) — **Drabynky (little ladders)** — Short rungs bridge pairs of long lines. [1](<https://nz.lviv.ua/archiv/2012-1/13.pdf>)
- [04 · interpretation](../src/ManagedCode.Vizerunok/patterns/rizba/motifs/04.json) — **Kruzhechky (little circles)** — Round inlays of a different wood colour. [1](<https://nz.lviv.ua/archiv/2012-1/13.pdf>)
- [05 · interpretation](../src/ManagedCode.Vizerunok/patterns/rizba/motifs/05.json) — **Zubtsi (teeth)** — A row of triangles, called teeth with heads when topped by circles. [1](<https://nz.lviv.ua/archiv/2012-1/13.pdf>)

### Sources

1. [Dmytro Skilskyi. Techniques of artistic woodworking](<https://nz.lviv.ua/archiv/2012-1/13.pdf>) — Regional history and technique
2. [Hutsul artistic wood carving is now on the national list of elements of the intangible cultural heritage of Ukraine](<https://www.kmu.gov.ua/news/vidteper-tradytsiia-hutsulskoho-khudozhnoho-derevorizblennia-sered-natsionalnoho-pereliku-elementiv-nematerialnoi-kulturnoi-spadshchyny-ukrainy>) — Local practice and makers
3. [Yu. Yusypchuk · Carving and metalwork](<https://nz.lviv.ua/archiv/2018-5/13.pdf>) — Carving in the first half of the 19th century
4. [Museum of Folk Art of Hutsulshchyna and Pokuttia · Wood](<https://kolomyya.org/museum/wood.htm>) — Carved objects from the Kosiv area
5. [The Shkribliak family](<https://uk.wikipedia.org/wiki/%D0%A8%D0%BA%D1%80%D1%96%D0%B1%D0%BB%D1%8F%D0%BA%D0%B8>) — Further reading

<a id="mosiazh"></a>

## Hutsul brasswork

[`mosiazh`](../src/ManagedCode.Vizerunok/patterns/mosiazh/pattern.json) · Hutsul region, including Richka and Brustury in the Kosiv area, Verkhovyna and Krasnoillia [3](<https://esu.com.ua/article-69400>) [2](<https://zaxid.net/traditsiyu_mosyazhnitstva_gutsulshhini_vnesli_do_nematerialnoyi_kulturnoyi_spadshhini_n1613629>)

**Earliest evidence** — A study of Hutsul metalwork covers necklaces in the first half of the nineteenth century. [4](<https://lib-repo.pnu.edu.ua/bitstream/123456789/15520/1/%E2%84%965%20%D0%AE%D1%81%D0%B8%D0%BF%D1%87%D1%83%D0%BA%20%D0%9D%D0%B0%D1%80%D0%BE%D0%B4%D0%BE%D0%B7%D0%BD%D0%B0%D0%B2%D1%87%D1%96%20%D0%B7%D0%BE%D1%88%D0%B8%D1%82%D0%B8.pdf#page=6>)

Some clasps on Hutsul necklaces measure seven centimetres across. [1](<https://ntp.kolomyya.org/museum/publications/05.htm>)

**Technique** — Metalworkers ornament the two plates of a clasp by chasing or cutting openwork into the metal. [1](<https://ntp.kolomyya.org/museum/publications/05.htm>) [3](<https://esu.com.ua/article-69400>)

**Use** — Chased designs decorate the two halves of necklace clasps. [1](<https://ntp.kolomyya.org/museum/publications/05.htm>) [3](<https://esu.com.ua/article-69400>)

**Colours** — Brass, later also nickel silver. [3](<https://esu.com.ua/article-69400>)

**Our composition** — motifs around a centre. [1](<https://ntp.kolomyya.org/museum/publications/05.htm>) [3](<https://esu.com.ua/article-69400>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/mosiazh/motifs/01.json) — **Kryvulka (zigzag)** — In our drawing, a fine zigzag circles the rays. [2](<https://zaxid.net/traditsiyu_mosyazhnitstva_gutsulshhini_vnesli_do_nematerialnoyi_kulturnoyi_spadshhini_n1613629>) [3](<https://esu.com.ua/article-69400>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/mosiazh/motifs/02.json) — **Sontse (sun)** — A wheel with four, six or eight spokes. [1](<https://ntp.kolomyya.org/museum/publications/05.htm>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/mosiazh/motifs/03.json) — **Ruzha (rosette)** — The museum describes a six-armed rosette. Our version has eight rays. [1](<https://ntp.kolomyya.org/museum/publications/05.htm>) [2](<https://zaxid.net/traditsiyu_mosyazhnitstva_gutsulshhini_vnesli_do_nematerialnoyi_kulturnoyi_spadshhini_n1613629>)
- [04 · interpretation](../src/ManagedCode.Vizerunok/patterns/mosiazh/motifs/04.json) — **Hrabelky (little rakes)** — In our drawing, three short teeth rise from a crossbar. [2](<https://zaxid.net/traditsiyu_mosyazhnitstva_gutsulshhini_vnesli_do_nematerialnoyi_kulturnoyi_spadshhini_n1613629>) [3](<https://esu.com.ua/article-69400>)
- [05 · interpretation](../src/ManagedCode.Vizerunok/patterns/mosiazh/motifs/05.json) — **Ochkate (ringed dots)** — In our drawing, a ring surrounds each raised dot. [2](<https://zaxid.net/traditsiyu_mosyazhnitstva_gutsulshhini_vnesli_do_nematerialnoyi_kulturnoyi_spadshhini_n1613629>) [3](<https://esu.com.ua/article-69400>)

### Sources

1. [Hutsul jewellery. Kolomyia Museum of Folk Art of Hutsulshchyna and Pokuttia](<https://ntp.kolomyya.org/museum/publications/05.htm>) — Objects and their decoration
2. [Hutsul brasswork joins the intangible cultural heritage list](<https://zaxid.net/traditsiyu_mosyazhnitstva_gutsulshhini_vnesli_do_nematerialnoyi_kulturnoyi_spadshhini_n1613629>) — Local practice and makers
3. [Brasswork. Encyclopedia of Modern Ukraine](<https://esu.com.ua/article-69400>) — Regional history and technique
4. [Carving and metalwork in the Hutsul region in the first half of the 19th century](<https://lib-repo.pnu.edu.ua/bitstream/123456789/15520/1/%E2%84%965%20%D0%AE%D1%81%D0%B8%D0%BF%D1%87%D1%83%D0%BA%20%D0%9D%D0%B0%D1%80%D0%BE%D0%B4%D0%BE%D0%B7%D0%BD%D0%B0%D0%B2%D1%87%D1%96%20%D0%B7%D0%BE%D1%88%D0%B8%D1%82%D0%B8.pdf#page=6>) — A study of Hutsul metalwork covers necklaces in the first half of the nineteenth century.
5. [Brasswork](<https://uk.wikipedia.org/wiki/%D0%9C%D0%BE%D1%81%D1%8F%D0%B6%D0%BD%D0%B8%D1%86%D1%82%D0%B2%D0%BE>) — Further reading

<a id="plakhta"></a>

## Plakhty of Chernihiv region

[`plakhta`](../src/ManagedCode.Vizerunok/patterns/plakhta/pattern.json) · Chernihiv oblast, Left Bank Ukraine [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>)

**Earliest evidence** — The Chernihiv Historical Museum holds a late 18th-century plakhta from the Tarnovsky collection, I-122. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>)

The oldest example in the Chernihiv collection dates to the late 18th century. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>) Women wore plakhty throughout Chernihiv region. In the 20th century the Dihtiari cooperative wove them for choirs and dance groups. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>) [2](<https://www.museum-ukraine.info/?p=11557>)

**Technique** — Coloured warp and weft bands cross to form checks. Weavers fill the checks with small geometric motifs. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>)

**Use** — Weavers fill checks with motifs on a wrap worn at the waist. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>)

**Colours** — On I-122 white cotton, mustard silk and red wool stand out against blue. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>)

**Our composition** — a repeating field. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/plakhta/motifs/01.json) — **Rozetka (rosette)** — A flower fits inside a single check. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/plakhta/motifs/02.json) — **Chotyrychastynnyi romb (four-part diamond)** — Four small diamonds make a larger one. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/plakhta/motifs/03.json) — **Zirka (star)** — Each star has eight long points and a tiny diamond at its centre. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>)
- [04 · interpretation](../src/ManagedCode.Vizerunok/patterns/plakhta/motifs/04.json) — **Kartky (checks)** — Thin stripes divide the cloth into squares. [1](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>)
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/plakhta/motifs/05.json) — Unnamed. Full plakhta, four white float groups. [3](<https://honchar.org.ua/collections/detail/2812>) · Makyshyn, Chernihiv district and oblast, Eastern Polissia, late 19th century

### Sources

1. [Vira Zaichenko. Plakhty of the Tarnovskyi Chernihiv Historical Museum](<https://choim.org/wp-content/uploads/2017/01/%D0%A1%D0%BA%D0%B0%D1%80%D0%B1%D0%BD%D0%B8%D1%86%D1%8F-%E2%84%96-11.pdf#page=13>) — Objects and their decoration
2. [Plakhty of the Tarnovskyi Chernihiv Historical Museum](<https://www.museum-ukraine.info/?p=11557>) — Local practice and makers
3. [Ivan Honchar Museum · KN-1030](<https://honchar.org.ua/collections/detail/2812>) — Full plakhta, four white float groups
4. [Plakhta](<https://uk.wikipedia.org/wiki/%D0%9F%D0%BB%D0%B0%D1%85%D1%82%D0%B0>) — Further reading

<a id="kots"></a>

## Kharkiv kots carpets

[`kots`](../src/ManagedCode.Vizerunok/patterns/kots/pattern.json) · Kharkiv, Valky and Koviahy, Kharkiv oblast [1](<https://museum.kh.ua/doslidzhennia/publikatsii/481/>) [3](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=29>)

**Earliest evidence** — The Kharkiv museum records the trade in the 18th century. Pavliuk illustrates surviving 19th-century rugs. [1](<https://museum.kh.ua/doslidzhennia/publikatsii/481/>) [4](<https://www.culturology.academy/wp-content/uploads/KD27_Pavliuk.pdf>)

The trade had declined by 1902. The museum preserves three rugs. On the horse blanket, bare areas between tufts form part of the design, according to the Nakypilo interview. [1](<https://museum.kh.ua/doslidzhennia/publikatsii/481/>) [2](<https://radio.nakypilo.ua/vidnovyty-zabute-tradyczijne-harkivske-koczarstvo/>) [4](<https://www.culturology.academy/wp-content/uploads/KD27_Pavliuk.pdf>) The revival draws on these examples. The national inventory records the safeguarding practice. [3](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=29>) [2](<https://radio.nakypilo.ua/vidnovyty-zabute-tradyczijne-harkivske-koczarstvo/>)

**Technique** — Weavers tie long tufts of wool in rows and separate the rows with bands of plain weave. [1](<https://museum.kh.ua/doslidzhennia/publikatsii/481/>)

**Use** — Areas with and without pile form a design on a horse blanket. [4](<https://www.culturology.academy/wp-content/uploads/KD27_Pavliuk.pdf>) [2](<https://radio.nakypilo.ua/vidnovyty-zabute-tradyczijne-harkivske-koczarstvo/>)

**Colours** — The museum describes blue, red, white and green wool. [1](<https://museum.kh.ua/doslidzhennia/publikatsii/481/>)

**Our composition** — a repeating field. [4](<https://www.culturology.academy/wp-content/uploads/KD27_Pavliuk.pdf>) [1](<https://museum.kh.ua/doslidzhennia/publikatsii/481/>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/kots/motifs/01.json) — **Rombova sitka (diamond lattice)** — Our version of a lattice of diamonds. [4](<https://www.culturology.academy/wp-content/uploads/KD27_Pavliuk.pdf>) [1](<https://museum.kh.ua/doslidzhennia/publikatsii/481/>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/kots/motifs/02.json) — **Romb (diamond)** — A small diamond sits inside a larger one. [1](<https://museum.kh.ua/doslidzhennia/publikatsii/481/>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/kots/motifs/03.json) — **Kaima (border)** — Our border follows the lozenge grid. [4](<https://www.culturology.academy/wp-content/uploads/KD27_Pavliuk.pdf>) [1](<https://museum.kh.ua/doslidzhennia/publikatsii/481/>)
- [04 · interpretation](../src/ManagedCode.Vizerunok/patterns/kots/motifs/04.json) — Unnamed. Circle after Babenko’s description as reported by Nakypilo. [2](<https://radio.nakypilo.ua/vidnovyty-zabute-tradyczijne-harkivske-koczarstvo/>) [4](<https://www.culturology.academy/wp-content/uploads/KD27_Pavliuk.pdf>)
- [05 · interpretation](../src/ManagedCode.Vizerunok/patterns/kots/motifs/05.json) — Unnamed. Semicircles after Babenko’s description as reported by Nakypilo. [2](<https://radio.nakypilo.ua/vidnovyty-zabute-tradyczijne-harkivske-koczarstvo/>) [4](<https://www.culturology.academy/wp-content/uploads/KD27_Pavliuk.pdf>)

### Sources

1. [The growth of kots weaving in the Kharkiv region. Kharkiv Historical Museum](<https://museum.kh.ua/doslidzhennia/publikatsii/481/>) — Objects and their decoration
2. [Bringing back the forgotten: traditional Kharkiv kots weaving](<https://radio.nakypilo.ua/vidnovyty-zabute-tradyczijne-harkivske-koczarstvo/>) — Local practice and makers
3. [National list of elements of the intangible cultural heritage of Ukraine (Ministry of Culture of Ukraine, July 2024)](<https://mincult.gov.ua/wp-content/uploads/2024/07/naczionalnyj-perelik-elementiv-nks-2.pdf#page=29>) — Heritage listing, p. 29 (2024)
4. [Pavliuk · Kharkiv kots weaving](<https://www.culturology.academy/wp-content/uploads/KD27_Pavliuk.pdf>) — Historic pile rugs, illustrations on pp. 5–7 of PDF
5. [Kots](<https://uk.wikipedia.org/wiki/%D0%9A%D0%BE%D1%86>) — Further reading

<a id="bereg"></a>

## Bereg weaving and cross-stitch

[`bereg`](../src/ManagedCode.Vizerunok/patterns/bereg/pattern.json) · Hungarian communities of historic Bereg in Zakarpattia. Velyki Berehy is a modern teaching centre. [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>) [2](<https://dspace.kme.org.ua/server/api/core/bitstreams/77adae4f-5d44-4cd0-9346-86caa2990a5d/content#page=32>) [3](<https://www.karpataljainepfoiskola.hu/nagyberegi-szottes/>)

**Earliest evidence** — The Polonyi Museum in Berehove preserves two embroidered men’s aprons from Velyka Dobron, early 20th century. The museum dates the spread of red and black in Bereg embroidery to the 19th and 20th centuries. [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>)

The regional association describes red and blue or red and black embroidery on towels and tablecloths before the 1930s. The Velyki Berehy school museum opened in 1992. [3](<https://www.karpataljainepfoiskola.hu/nagyberegi-szottes/>) [2](<https://dspace.kme.org.ua/server/api/core/bitstreams/77adae4f-5d44-4cd0-9346-86caa2990a5d/content#page=32>)

**Technique** — Weavers pick out patterns in bands. Some of the same plant motifs also appear in cross-stitch. [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>)

**Use** — Weavers pick out bands of plant motifs on cloth. [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>)

**Colours** — Red and blue are the oldest pairing reported by the museum. Red and black spread in the 19th and 20th centuries. [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>)

**Our composition** — pairs along an axis or parallel bands. [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>) [3](<https://www.karpataljainepfoiskola.hu/nagyberegi-szottes/>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/bereg/motifs/01.json) — **Tiulpan (tulip)** — Three stepped petals rise above two leaves. [3](<https://www.karpataljainepfoiskola.hu/nagyberegi-szottes/>) [2](<https://dspace.kme.org.ua/server/api/core/bitstreams/77adae4f-5d44-4cd0-9346-86caa2990a5d/content#page=32>) [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/bereg/motifs/02.json) — **Hvozdyka (carnation)** — The flower has a broad, notched crown. [3](<https://www.karpataljainepfoiskola.hu/nagyberegi-szottes/>) [2](<https://dspace.kme.org.ua/server/api/core/bitstreams/77adae4f-5d44-4cd0-9346-86caa2990a5d/content#page=32>) [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/bereg/motifs/03.json) — **Zholud (acorn)** — A broad cap sits on a tapered nut. [3](<https://www.karpataljainepfoiskola.hu/nagyberegi-szottes/>) [2](<https://dspace.kme.org.ua/server/api/core/bitstreams/77adae4f-5d44-4cd0-9346-86caa2990a5d/content#page=32>) [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>)
- [04 · interpretation](../src/ManagedCode.Vizerunok/patterns/bereg/motifs/04.json) — **Dubovyi lystok (oak leaf)** — The lobes of the leaf spread out in pairs. [3](<https://www.karpataljainepfoiskola.hu/nagyberegi-szottes/>) [2](<https://dspace.kme.org.ua/server/api/core/bitstreams/77adae4f-5d44-4cd0-9346-86caa2990a5d/content#page=32>) [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>)
- [05 · interpretation](../src/ManagedCode.Vizerunok/patterns/bereg/motifs/05.json) — **Hranat (pomegranate)** — A little crown tops the rounded fruit. [3](<https://www.karpataljainepfoiskola.hu/nagyberegi-szottes/>) [2](<https://dspace.kme.org.ua/server/api/core/bitstreams/77adae4f-5d44-4cd0-9346-86caa2990a5d/content#page=32>) [1](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>)

### Sources

1. [The Katalin Polónyi Museum of Textiles and the Bereg woven products](<https://cbc-artspace.com/locations/a-polonyi-katalin-textilmuzeum-es-a-beregi-szottes-muzej-tekstilyu-imeni-katalina-poloniya-ta-berezkogo-tkacztva/>) — Objects and their decoration
2. [Study of the tourism resources of Velyki Berehy community (Berehove district)](<https://dspace.kme.org.ua/server/api/core/bitstreams/77adae4f-5d44-4cd0-9346-86caa2990a5d/content#page=32>) — Regional history and technique
3. [Beregi szőttes és nagyberegi szőttesmúzeum](<https://www.karpataljainepfoiskola.hu/nagyberegi-szottes/>) — Local practice and terminology
4. [Bereg cross stitch](<https://en.wikipedia.org/wiki/Bereg_cross_stitch>) — Further reading

<a id="vybiika"></a>

## Vybiika block printing

[`vybiika`](../src/ManagedCode.Vizerunok/patterns/vybiika/pattern.json) · Boiko region and foothills, around Staryi Sambir, Sambir and Drohobych, Lviv oblast [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)

**Earliest evidence** — Boliuk describes late 19th-century printing blocks from Halivka. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)

Ivan Franko recorded the names of the designs in 1904. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>) A museum collection also documents printed skirts in the early 20th century. [3](<https://www.ifkm.if.ua/page237.html>)

**Technique** — Carved blocks transfer a repeating pattern to cloth. The motif names here come from western Ukraine. The Chernihiv collection offers a comparison. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)

**Use** — Printers repeat a block across cloth for garments. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)

**Colours** — Dark blue or black paint on linen, sometimes both. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)

**Our composition** — a repeating field. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)

### Motifs

- [01 · interpretation](../src/ManagedCode.Vizerunok/patterns/vybiika/motifs/01.json) — **Barvinkania (flower)** — Eight petals surround the centre. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)
- [02 · interpretation](../src/ManagedCode.Vizerunok/patterns/vybiika/motifs/02.json) — **Dziabkania (dots)** — Larger and smaller dots repeat in rows. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)
- [03 · interpretation](../src/ManagedCode.Vizerunok/patterns/vybiika/motifs/03.json) — **Duhanystyi (stripes)** — Thin stripes run beside heavier lines. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)
- [04 · interpretation](../src/ManagedCode.Vizerunok/patterns/vybiika/motifs/04.json) — **Ustrikania (small motifs in strips)** — Tiny diamonds line up in narrow strips. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)
- [05 · interpretation](../src/ManagedCode.Vizerunok/patterns/vybiika/motifs/05.json) — **Haluzania (branch)** — Leaves follow a curving branch. [1](<https://nz.lviv.ua/archiv/2020-4/11.pdf>)

### Sources

1. [Oleh Boliuk. Printing blocks of western Ukraine: types of form, kinds of carving, decorative motifs](<https://nz.lviv.ua/archiv/2020-4/11.pdf>) — Regional history and technique
2. [Block printing on cloth](<https://uk.wikipedia.org/wiki/%D0%92%D0%B8%D0%B1%D1%96%D0%B9%D0%BA%D0%B0_%D1%82%D0%BA%D0%B0%D0%BD%D0%B8%D0%BD%D0%B8>) — Further reading
3. [The ancient art of block printing. Boiko printed skirts from the Ivano-Frankivsk Regional Museum of Local History](<https://www.ifkm.if.ua/page237.html>) — The museum describes printed skirts from the early twentieth century.

<a id="hirsivka"></a>

## Azov Bulgarian silk towels

[`hirsivka`](../src/ManagedCode.Vizerunok/patterns/hirsivka/pattern.json) · Hirsivka, Zaporizhzhia oblast, where the museum acquired the towels [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>) [3](<https://insula.in.ua/wp-content/uploads/2019/08/%D0%97%D0%B0%D0%BF%D0%BE%D0%B2%D1%96%D0%B4%D0%BD%D0%B0-%D0%A5%D0%BE%D1%80%D1%82%D0%B8%D1%86%D1%8F.-2018..pdf11.pdf#page=180>)

**Earliest evidence** — Chaika dates the four silk pishkiri to the late 19th and early 20th centuries. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>)

In June 1981 the regional museum bought four towels in Hirsivka. Their weaving locations are unknown. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>)

**Technique** — Homespun silk with drawn threads, embroidery and handmade lace. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>)

**Use** — Bulgarian households hung decorative towels on walls and at windows. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>)

**Colours** — Cream silk and brownish ends on Etn-460, white and yellow silk on Etn-461. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>)

**Our composition** — parallel bands or a central medallion and border. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>)

### Motifs

- [01 · transcription](../src/ManagedCode.Vizerunok/patterns/hirsivka/motifs/01.json) — Unnamed. Dragon in the centre of the towel. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>) · Hirsivka, acquisition only, Late 19th to early 20th century
- [02 · transcription](../src/ManagedCode.Vizerunok/patterns/hirsivka/motifs/02.json) — Unnamed. Folded wing, left of the neck. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>) · Hirsivka, acquisition only, Late 19th to early 20th century
- [03 · transcription](../src/ManagedCode.Vizerunok/patterns/hirsivka/motifs/03.json) — Unnamed. Crossing of the yellow stripes above the dragon. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>) · Hirsivka, acquisition only, Late 19th to early 20th century
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/hirsivka/motifs/04.json) — Unnamed. Dark stepped corner on the right towel. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>) · Hirsivka, acquisition only, Late 19th to early 20th century
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/hirsivka/motifs/05.json) — Unnamed. Small angular unit at the left edge. [2](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>) · Hirsivka, acquisition only, Late 19th to early 20th century

### Sources

1. [Rushnyk](<https://uk.wikipedia.org/wiki/%D0%A0%D1%83%D1%88%D0%BD%D0%B8%D0%BA>) — Further reading
2. [Household objects of the Bulgarians of the Azov region on display at the Zaporizhzhia Regional Museum of Local History](<https://files.znu.edu.ua/files/Bibliobooks/Inshi67/0049210.pdf#page=18>) — Museum Bulletin 19, pp. 18–20, fig. 1. Silk towels Etn-459–462.
3. [A. Budnikova · Khortytsia, printed p. 182](<https://insula.in.ua/wp-content/uploads/2019/08/%D0%97%D0%B0%D0%BF%D0%BE%D0%B2%D1%96%D0%B4%D0%BD%D0%B0-%D0%A5%D0%BE%D1%80%D1%82%D0%B8%D1%86%D1%8F.-2018..pdf11.pdf#page=180>) — Other textiles of the Bulgarian community, apron Tsh-590

<a id="holovanivsk"></a>

## Bird motifs of Holovanivsk district

[`holovanivsk`](../src/ManagedCode.Vizerunok/patterns/holovanivsk/pattern.json) · Holovanivsk district, Kirovohrad oblast, village unknown [2](<https://honchar.org.ua/collections/detail/3603>)

**Earliest evidence** — The museum assigns shirt KN-21619 to the first half of the 20th century. [2](<https://honchar.org.ua/collections/detail/3603>)

The museum identifies the district of manufacture. The record leaves the village and maker unknown. [2](<https://honchar.org.ua/collections/detail/3603>)

**Technique** — The record lists cross-stitch, verkhoplut and embroidery over gathers. [2](<https://honchar.org.ua/collections/detail/3603>)

**Use** — Paired birds occupy the shoulders. Small flowers line the collar. [2](<https://honchar.org.ua/collections/detail/3603>)

**Colours** — Red flowers and dark outlines on pale cloth. [2](<https://honchar.org.ua/collections/detail/3603>) [3](<https://babayelka.kr.ua/news/82-traditsiini-vishiti-sorochki-kirovohradschini-istoriia-ta-elementi>)

**Our composition** — parallel bands or a repeating field. [2](<https://honchar.org.ua/collections/detail/3603>)

### Motifs

- [01 · transcription](../src/ManagedCode.Vizerunok/patterns/holovanivsk/motifs/01.json) — Unnamed. Bird facing right. [2](<https://honchar.org.ua/collections/detail/3603>) · Holovanivsk district, Kirovohrad oblast, village unknown, First half of the 20th century
- [02 · transcription](../src/ManagedCode.Vizerunok/patterns/holovanivsk/motifs/02.json) — Unnamed. Red wing within the dark outline. [2](<https://honchar.org.ua/collections/detail/3603>) · Holovanivsk district, Kirovohrad oblast, village unknown, First half of the 20th century
- [03 · transcription](../src/ManagedCode.Vizerunok/patterns/holovanivsk/motifs/03.json) — Unnamed. Sloping tail feathers. [2](<https://honchar.org.ua/collections/detail/3603>) · Holovanivsk district, Kirovohrad oblast, village unknown, First half of the 20th century
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/holovanivsk/motifs/04.json) — Unnamed. Flower between two leaves. [2](<https://honchar.org.ua/collections/detail/3603>) · Holovanivsk district, Kirovohrad oblast, village unknown, First half of the 20th century
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/holovanivsk/motifs/05.json) — Unnamed. Upright bud between the birds. [2](<https://honchar.org.ua/collections/detail/3603>) · Holovanivsk district, Kirovohrad oblast, village unknown, First half of the 20th century

### Sources

1. [Ukrainian embroidery](<https://uk.wikipedia.org/wiki/%D0%A3%D0%BA%D1%80%D0%B0%D1%97%D0%BD%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>) — Further reading
2. [Ivan Honchar Museum · KN-21619](<https://honchar.org.ua/collections/detail/3603>) — Place of creation, stitches, collar and shoulders
3. [Baba Yelka · Tsvitne field account](<https://babayelka.kr.ua/news/82-traditsiini-vishiti-sorochki-kirovohradschini-istoriia-ta-elementi>) — Regional field survey, embroidery in red and black

<a id="hutsul-pysanka"></a>

## Hutsul pysanky of the Kosiv area

[`hutsul-pysanka`](../src/ManagedCode.Vizerunok/patterns/hutsul-pysanka/pattern.json) · Moskalivka and Pistyn, historic Kosiv county, Ivano-Frankivsk oblast [2](<https://www.pysanka.org.ua/pysanka/p-238.html>) [3](<https://www.pysanka.org.ua/pysanka/p-049.html>) [4](<https://www.pysanka.org.ua/pysanka/p-060.html>)

**Earliest evidence** — The museum dates the Moskalivka egg EP 54762 to 1890. [2](<https://www.pysanka.org.ua/pysanka/p-238.html>)

The 1911 egg is recorded only to Kosiv county. The wedge designs on plate XVIII of Kulzhynskyi’s 1899 catalogue come from Podillia and are excluded here. [4](<https://www.pysanka.org.ua/pysanka/p-060.html>) [5](<https://omeka.nibu.kyiv.ua/files/original/69473cde95461e6d55795080c0fc78fe58cbefa2.pdf#page=208>)

**Technique** — Wax lines made with a stylus reserve successive colours. [2](<https://www.pysanka.org.ua/pysanka/p-238.html>) [3](<https://www.pysanka.org.ua/pysanka/p-049.html>) [6](<https://nz.lviv.ua/archiv/2024-5/24.pdf#page=20>)

**Use** — The bands cross on the egg from Moskalivka. On the Pistyn egg triangles fill the space between bands. [2](<https://www.pysanka.org.ua/pysanka/p-238.html>) [3](<https://www.pysanka.org.ua/pysanka/p-049.html>) [6](<https://nz.lviv.ua/archiv/2024-5/24.pdf#page=20>)

**Colours** — Light lines, yellow and green on a reddish ground in the Pistyn example. [2](<https://www.pysanka.org.ua/pysanka/p-238.html>) [3](<https://www.pysanka.org.ua/pysanka/p-049.html>) [6](<https://nz.lviv.ua/archiv/2024-5/24.pdf#page=20>)

**Our composition** — motifs around a centre or parallel bands. [2](<https://www.pysanka.org.ua/pysanka/p-238.html>) [3](<https://www.pysanka.org.ua/pysanka/p-049.html>) [4](<https://www.pysanka.org.ua/pysanka/p-060.html>)

### Motifs

- [01 · transcription](../src/ManagedCode.Vizerunok/patterns/hutsul-pysanka/motifs/01.json) — Unnamed. Pysanka, crossing of bands. [2](<https://www.pysanka.org.ua/pysanka/p-238.html>) · Moskalivka, Kosiv county, Ivano-Frankivsk oblast, Hutsul region, 1890 CE
- [02 · transcription](../src/ManagedCode.Vizerunok/patterns/hutsul-pysanka/motifs/02.json) — Unnamed. Pysanka, field between bands. [3](<https://www.pysanka.org.ua/pysanka/p-049.html>) · Pistyn, Kosiv county, Ivano-Frankivsk oblast, Hutsul region, first third of 20th century
- [03 · transcription](../src/ManagedCode.Vizerunok/patterns/hutsul-pysanka/motifs/03.json) — Unnamed. Pysanka, eight sectors. [4](<https://www.pysanka.org.ua/pysanka/p-060.html>) · Kosiv county, Ivano-Frankivsk oblast, Hutsul region, 1911 CE
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/hutsul-pysanka/motifs/04.json) — Unnamed. Cross above the triangular fields. [3](<https://www.pysanka.org.ua/pysanka/p-049.html>) · Pistyn, Kosiv county, Ivano-Frankivsk oblast, Hutsul region, first third of 20th century
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/hutsul-pysanka/motifs/05.json) — Unnamed. Crosshatching beside the triangles. [3](<https://www.pysanka.org.ua/pysanka/p-049.html>) · Pistyn, Kosiv county, Ivano-Frankivsk oblast, Hutsul region, first third of 20th century

### Sources

1. [Hutsul pysanka](<https://uk.wikipedia.org/wiki/%D0%93%D1%83%D1%86%D1%83%D0%BB%D1%8C%D1%81%D1%8C%D0%BA%D0%B0_%D0%BF%D0%B8%D1%81%D0%B0%D0%BD%D0%BA%D0%B0>) — Further reading
2. [Museum of Ethnography and Crafts, Lviv · EP 54762](<https://www.pysanka.org.ua/pysanka/p-238.html>) — Pysanka, crossing of bands
3. [Museum of Ethnography and Crafts, Lviv · EP 57176](<https://www.pysanka.org.ua/pysanka/p-049.html>) — Pysanka, field between bands
4. [Museum of Ethnography and Crafts, Lviv · EP 57849](<https://www.pysanka.org.ua/pysanka/p-060.html>) — Pysanka, eight sectors
5. [Description of a Collection of Folk Easter Eggs](<https://omeka.nibu.kyiv.ua/files/original/69473cde95461e6d55795080c0fc78fe58cbefa2.pdf#page=208>) — Plate 18, Podillia comparison only
6. [H. Ivashkiv · The Ethnology Notebooks 5](<https://nz.lviv.ua/archiv/2024-5/24.pdf#page=20>) — Pysanky from Pistyn

<a id="kozatska"></a>

## Shirtfront from Kozatska Sloboda

[`kozatska`](../src/ManagedCode.Vizerunok/patterns/kozatska/pattern.json) · Kozatska Sloboda, formerly Kniaze-Hryhorivka, Kherson oblast [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) [4](<https://cnap.vlep-gromada.gov.ua/news/174151-selo-kniaze-grigorivka-pereimenovane-na-selo-kozacka-sloboda>)

**Earliest evidence** — The museum dates the man’s shirt in photo 26 to the late 19th century. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>)

The catalogue uses Kniaze-Hryhorivka. The community records the change to Kozatska Sloboda in 2024. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) [4](<https://cnap.vlep-gromada.gov.ua/news/174151-selo-kniaze-grigorivka-pereimenovane-na-selo-kozacka-sloboda>)

**Technique** — The caption lists nyzynka, counted satin stitch and shtapivka for the shirt. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=26>)

**Use** — Diamond bands on the cuff echo the geometry of the shirtfront. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=26>)

**Colours** — Red with a thin black edge on white. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=26>)

**Our composition** — parallel bands or a repeating field. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=26>)

### Motifs

- [01 · transcription](../src/ManagedCode.Vizerunok/patterns/kozatska/motifs/01.json) — Unnamed. Shirtfront, group of nine lozenges. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=26>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) · Kniaze-Hryhorivka, now Kozatska Sloboda, former Velyka Lepetykha district, Kherson oblast, Lower Dnipro, late 19th century
- [02 · transcription](../src/ManagedCode.Vizerunok/patterns/kozatska/motifs/02.json) — Unnamed. Shirtfront, central lozenge with spot. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=26>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) · Kniaze-Hryhorivka, now Kozatska Sloboda, former Velyka Lepetykha district, Kherson oblast, Lower Dnipro, late 19th century
- [03 · transcription](../src/ManagedCode.Vizerunok/patterns/kozatska/motifs/03.json) — Unnamed. Shirtfront, six teeth of black edging. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=26>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) · Kniaze-Hryhorivka, now Kozatska Sloboda, former Velyka Lepetykha district, Kherson oblast, Lower Dnipro, late 19th century
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/kozatska/motifs/04.json) — Unnamed. Toothed diamond on the cuff. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=26>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) · Kniaze-Hryhorivka, now Kozatska Sloboda, former Velyka Lepetykha district, Kherson oblast, Lower Dnipro, late 19th century
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/kozatska/motifs/05.json) — Unnamed. One turned unit of the cuff border. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=26>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) · Kniaze-Hryhorivka, now Kozatska Sloboda, former Velyka Lepetykha district, Kherson oblast, Lower Dnipro, late 19th century

### Sources

1. [Ukrainian embroidery](<https://uk.wikipedia.org/wiki/%D0%A3%D0%BA%D1%80%D0%B0%D1%97%D0%BD%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>) — Further reading
2. [Museum of Folk Architecture and Life of Ukraine · “The Embroidered Amulet” · p. 25](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=25>) — Shirt catalogue, p. 25
3. [Museum of Folk Architecture and Life of Ukraine · “The Embroidered Amulet” · p. 26](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=26>) — Enlarged embroidery, photo 27
4. [Velyka Lepetykha community · name change](<https://cnap.vlep-gromada.gov.ua/news/174151-selo-kniaze-grigorivka-pereimenovane-na-selo-kozacka-sloboda>) — Village name change

<a id="malynivka"></a>

## Zaporizhzhia scroll bands

[`malynivka`](../src/ManagedCode.Vizerunok/patterns/malynivka/pattern.json) · Malynivka, Popivka and Fedorivka (Chubarivka in the catalogue), Zaporizhzhia oblast [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) [4](<https://fedorivkarada.gov.ua/news/23-informatsiia_pro_fedorivsku_silsku_radu_pologivskogo_raionu_zaporizkoi_oblasti.html>)

**Earliest evidence** — Pyrohiv dates the Malynivka and Chubarivka shirts to the late 19th century. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>)

Photo 19 groups shirts from three villages. The left detail in photo 20 may be from Malynivka, but has no separate village caption. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>)

**Technique** — Cross-stitch on homespun cloth. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>)

**Use** — Two bands cross the sleeve above separate sprigs. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>)

**Colours** — Red and black on pale cloth. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>)

**Our composition** — parallel bands or a repeating field. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>)

### Motifs

- [01 · transcription](../src/ManagedCode.Vizerunok/patterns/malynivka/motifs/01.json) — Unnamed. Sleeve, small scroll. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) · Zaporizhzhia oblast, Chubarivka, Malynivka and Popivka group. Possibly Malynivka, former Huliaipole district, late 19th to early 20th century, group
- [02 · transcription](../src/ManagedCode.Vizerunok/patterns/malynivka/motifs/02.json) — Unnamed. Sleeve, three red petals. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) · Zaporizhzhia oblast, Chubarivka, Malynivka and Popivka group. Possibly Malynivka, former Huliaipole district, late 19th to early 20th century, group
- [03 · transcription](../src/ManagedCode.Vizerunok/patterns/malynivka/motifs/03.json) — Unnamed. Sleeve, two-colour bud. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) · Zaporizhzhia oblast, Chubarivka, Malynivka and Popivka group. Possibly Malynivka, former Huliaipole district, late 19th to early 20th century, group
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/malynivka/motifs/04.json) — Unnamed. Dark double turn in the middle band at left. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) · Zaporizhzhia oblast, Chubarivka, Malynivka and Popivka group. Possibly Malynivka, former Huliaipole district, late 19th to early 20th century, group
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/malynivka/motifs/05.json) — Unnamed. Hanging bouquet on the left sleeve. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) · Zaporizhzhia oblast, Chubarivka, Malynivka and Popivka group. Possibly Malynivka, former Huliaipole district, late 19th to early 20th century, group

### Sources

1. [Ukrainian embroidery](<https://uk.wikipedia.org/wiki/%D0%A3%D0%BA%D1%80%D0%B0%D1%97%D0%BD%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>) — Further reading
2. [Museum of Folk Architecture and Life of Ukraine · “The Embroidered Amulet” · p. 20](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=20>) — Shirt catalogue, p. 20
3. [Museum of Folk Architecture and Life of Ukraine · “The Embroidered Amulet” · p. 21](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=21>) — Enlarged embroidery, photo 20
4. [Fedorivka council · Chubarivka in the catalogue](<https://fedorivkarada.gov.ua/news/23-informatsiia_pro_fedorivsku_silsku_radu_pologivskogo_raionu_zaporizkoi_oblasti.html>) — Village name change

<a id="narodychi"></a>

## Narodychi woven icon towels

[`narodychi`](../src/ManagedCode.Vizerunok/patterns/narodychi/pattern.json) · Narodychi, Zhytomyr oblast [2](<https://honchar.org.ua/collections/detail/1950>)

**Earliest evidence** — KN-1458 was woven in Narodychi in the second half of the 19th century. [2](<https://honchar.org.ua/collections/detail/1950>)

The museum calls this design u kozaky. In the region, households hung long towels above icons. [2](<https://honchar.org.ua/collections/detail/1950>) [3](<https://www.ukrinform.ua/rubric-regions/3029644-visivani-tradicii-zitomirskogo-polissa.html>)

**Technique** — The museum lists pick-up and inlaid weaving. [2](<https://honchar.org.ua/collections/detail/1950>)

**Use** — The patterned hanging measures 526 by 27 cm. [2](<https://honchar.org.ua/collections/detail/1950>)

**Colours** — Red and black threads against white. [2](<https://honchar.org.ua/collections/detail/1950>)

**Our composition** — parallel bands or a repeating field. [2](<https://honchar.org.ua/collections/detail/1950>)

### Motifs

- [01 · transcription](../src/ManagedCode.Vizerunok/patterns/narodychi/motifs/01.json) — Unnamed. Two-tone stepped cross. [2](<https://honchar.org.ua/collections/detail/1950>) · Narodychi, Zhytomyr oblast, Second half of the 19th century
- [02 · transcription](../src/ManagedCode.Vizerunok/patterns/narodychi/motifs/02.json) — Unnamed. Pale triangles against red. [2](<https://honchar.org.ua/collections/detail/1950>) · Narodychi, Zhytomyr oblast, Second half of the 19th century
- [03 · transcription](../src/ManagedCode.Vizerunok/patterns/narodychi/motifs/03.json) — Unnamed. Eight-point star with a red heart. [2](<https://honchar.org.ua/collections/detail/1950>) · Narodychi, Zhytomyr oblast, Second half of the 19th century
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/narodychi/motifs/04.json) — Unnamed. Small dark rhombus inside a pale star. [2](<https://honchar.org.ua/collections/detail/1950>) · Narodychi, Zhytomyr oblast, Second half of the 19th century
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/narodychi/motifs/05.json) — Unnamed. Alternating dark and light steps above the lozenge. [2](<https://honchar.org.ua/collections/detail/1950>) · Narodychi, Zhytomyr oblast, Second half of the 19th century

### Sources

1. [Rushnyk](<https://uk.wikipedia.org/wiki/%D0%A0%D1%83%D1%88%D0%BD%D0%B8%D0%BA>) — Further reading
2. [Ivan Honchar Museum · KN-1458](<https://honchar.org.ua/collections/detail/1950>) — Woven hanging, bands and the name u kozaky
3. [Embroidery traditions of Zhytomyr Polissia](<https://www.ukrinform.ua/rubric-regions/3029644-visivani-tradicii-zitomirskogo-polissa.html>) — Regional museum, icon hangings

<a id="rudivka"></a>

## Rudivka sleeve, 1914

[`rudivka`](../src/ManagedCode.Vizerunok/patterns/rudivka/pattern.json) · Rudivka, Svatove district, Luhansk oblast [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>)

**Earliest evidence** — Pyrohiv dates the full-length Rudivka shirt in photo 7 to 1914. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>)

The shirt at right in photo 7 has a red and blue sleeve. Other examples on the same plate use whitework. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>)

**Technique** — Counted crosses on a shirt made from three widths of cloth. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=9>)

**Use** — A line of small flowers runs beside the long branches on the sleeve. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=9>)

**Colours** — Blue and red on light cloth. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=9>)

**Our composition** — parallel bands or a repeating field. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=9>)

### Motifs

- [01 · transcription](../src/ManagedCode.Vizerunok/patterns/rudivka/motifs/01.json) — Unnamed. Sleeve, two-colour flower. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=9>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>) · Rudivka, Svatove district, Luhansk oblast, Slobozhanshchyna, 1914 CE
- [02 · transcription](../src/ManagedCode.Vizerunok/patterns/rudivka/motifs/02.json) — Unnamed. Sleeve, seven blue offshoots. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=9>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>) · Rudivka, Svatove district, Luhansk oblast, Slobozhanshchyna, 1914 CE
- [03 · transcription](../src/ManagedCode.Vizerunok/patterns/rudivka/motifs/03.json) — Unnamed. Sleeve, red pairs at the junction. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=9>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>) · Rudivka, Svatove district, Luhansk oblast, Slobozhanshchyna, 1914 CE
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/rudivka/motifs/04.json) — Unnamed. Fork at the very top of the blue stem. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=9>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>) · Rudivka, Svatove district, Luhansk oblast, Slobozhanshchyna, 1914 CE
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/rudivka/motifs/05.json) — Unnamed. Foot of the flower, blue stitches between the red petals. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=9>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>) · Rudivka, Svatove district, Luhansk oblast, Slobozhanshchyna, 1914 CE

### Sources

1. [Ukrainian embroidery](<https://uk.wikipedia.org/wiki/%D0%A3%D0%BA%D1%80%D0%B0%D1%97%D0%BD%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>) — Further reading
2. [Museum of Folk Architecture and Life of Ukraine · “The Embroidered Amulet” · p. 8](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=8>) — Shirt catalogue, p. 8
3. [Museum of Folk Architecture and Life of Ukraine · “The Embroidered Amulet” · p. 9](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=9>) — Enlarged embroidery, photo 8
4. [“The unique code of a region”: a book on embroidered shirts of the Luhansk region presented in Kyiv](<https://v-variant.com.ua/vyshyti-sorochky-luhanshchyny-2/>) — Skhidnyi Variant on the regional album of embroidered shirts

<a id="subotiv"></a>

## Embroidered towels of Subotiv

[`subotiv`](../src/ManagedCode.Vizerunok/patterns/subotiv/pattern.json) · Subotiv, Cherkasy oblast [2](<https://honchar.org.ua/collections/detail/1193>)

**Earliest evidence** — The museum dates the towel KN-163 from Subotiv to the early 20th century. [2](<https://honchar.org.ua/collections/detail/1193>)

The museum numbers ten bands. Some stitches recur in several of them. [3](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_163.pdf#page=1>)

**Technique** — Cutwork with windows, satin stitch, retiaz and cross-stitch. [2](<https://honchar.org.ua/collections/detail/1193>) [3](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_163.pdf#page=1>)

**Use** — Ten embroidered bands run across the end. [2](<https://honchar.org.ua/collections/detail/1193>) [3](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_163.pdf#page=1>)

**Colours** — Red, black and white on light fabric. [2](<https://honchar.org.ua/collections/detail/1193>) [3](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_163.pdf#page=1>)

**Our composition** — parallel bands or a repeating field. [2](<https://honchar.org.ua/collections/detail/1193>)

### Motifs

- [01 · transcription](../src/ManagedCode.Vizerunok/patterns/subotiv/motifs/01.json) — Unnamed. Leaf fan along the outer edge. [2](<https://honchar.org.ua/collections/detail/1193>) · Subotiv, Cherkasy oblast, Early 20th century
- [02 · transcription](../src/ManagedCode.Vizerunok/patterns/subotiv/motifs/02.json) — Unnamed. Rosette with an open centre. [2](<https://honchar.org.ua/collections/detail/1193>) · Subotiv, Cherkasy oblast, Early 20th century
- [03 · transcription](../src/ManagedCode.Vizerunok/patterns/subotiv/motifs/03.json) — Unnamed. Small cross between the fans. [2](<https://honchar.org.ua/collections/detail/1193>) · Subotiv, Cherkasy oblast, Early 20th century
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/subotiv/motifs/04.json) — Unnamed. Triangle above the openwork. [2](<https://honchar.org.ua/collections/detail/1193>) · Subotiv, Cherkasy oblast, Early 20th century
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/subotiv/motifs/05.json) — Unnamed. Cross and paired caps in the lowest row. [2](<https://honchar.org.ua/collections/detail/1193>) · Subotiv, Cherkasy oblast, Early 20th century

### Sources

1. [Rushnyk](<https://uk.wikipedia.org/wiki/%D0%A0%D1%83%D1%88%D0%BD%D0%B8%D0%BA>) — Further reading
2. [Ivan Honchar Museum · KN-163](<https://honchar.org.ua/collections/detail/1193>) — Embroidered towel, ten bands
3. [O. Shuliar, N. Holubnycha · chart of KN-163](<https://baza.honchar.org.ua/upload/2021/12/Honchar_museum_katalog_vishivok_KN_163.pdf#page=1>) — O. Shuliar and N. Holubnycha, band sequence, photos by N. Telikova
4. [S. Kosiak · regional comparison, printed pp. 95–96](<https://er.chdtu.edu.ua/bitstream/ChSTU/1900/1/%D0%9A%D1%83%D0%BB%D1%8C%D1%82%D1%83%D1%80%D0%BD%D0%BE-%D1%96%D1%81%D1%82%D0%BE%D1%80%D0%B8%D1%87%D0%BD%D0%B0%20%D1%81%D0%BF%D0%B0%D0%B4%D1%89%D0%B8%D0%BD%D0%B0_%D0%A7%D0%B0%D1%81%D1%82%D0%B8%D0%BD%D0%B0%201.pdf#page=96>) — Regional comparison, pp. 95–96

<a id="volnovakha"></a>

## Rose sleeves from the Volnovakha area

[`volnovakha`](../src/ManagedCode.Vizerunok/patterns/volnovakha/pattern.json) · Yehorivka, Zachativka and Nikolske, Volnovakha district, Donetsk oblast [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>)

**Earliest evidence** — The three shirts in photo 17 date to the early 20th century. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>)

The museum names the villages as a group. Photo 18 gives no village for the detail. Printed flower designs circulated widely. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>) [4](<https://honchar.org.ua/events/lektsiya-pro-brokarivsku-vyshyvku-oleksandra-storchaj-i535>)

**Technique** — Cross-stitch with small changes of colour inside the blooms. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>)

**Use** — Roses run across the upper sleeve and stand apart below the gathers. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>)

**Colours** — Red petals and black leaves on white. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>)

**Our composition** — parallel bands or a repeating field. [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>) [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>)

### Motifs

- [01 · transcription](../src/ManagedCode.Vizerunok/patterns/volnovakha/motifs/01.json) — Unnamed. Sleeve, flower on narrow edging. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>) · Yehorivka, Zachativka and Nikolske group, Volnovakha district, Donetsk oblast, Steppe. Village of this piece unconfirmed, early 20th century
- [02 · transcription](../src/ManagedCode.Vizerunok/patterns/volnovakha/motifs/02.json) — Unnamed. Sleeve, flower with white openings. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>) · Yehorivka, Zachativka and Nikolske group, Volnovakha district, Donetsk oblast, Steppe. Village of this piece unconfirmed, early 20th century
- [03 · transcription](../src/ManagedCode.Vizerunok/patterns/volnovakha/motifs/03.json) — Unnamed. Sleeve, link in lozenge chain. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>) · Yehorivka, Zachativka and Nikolske group, Volnovakha district, Donetsk oblast, Steppe. Village of this piece unconfirmed, early 20th century
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/volnovakha/motifs/04.json) — Unnamed. Rose below the gathers, leftmost sprig. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>) · Yehorivka, Zachativka and Nikolske group, Volnovakha district, Donetsk oblast, Steppe. Village of this piece unconfirmed, early 20th century
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/volnovakha/motifs/05.json) — Unnamed. Small sprig below the gathers on the left. [3](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>) [2](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>) · Yehorivka, Zachativka and Nikolske group, Volnovakha district, Donetsk oblast, Steppe. Village of this piece unconfirmed, early 20th century

### Sources

1. [Ukrainian embroidery](<https://uk.wikipedia.org/wiki/%D0%A3%D0%BA%D1%80%D0%B0%D1%97%D0%BD%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>) — Further reading
2. [Museum of Folk Architecture and Life of Ukraine · “The Embroidered Amulet” · p. 18](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=18>) — Shirt catalogue, p. 18
3. [Museum of Folk Architecture and Life of Ukraine · “The Embroidered Amulet” · p. 19](<https://www.pyrohiv.com/upload/product/1737590400/file_6792507e74b95.pdf#page=19>) — Enlarged embroidery, photo 18
4. [Honchar Museum · Oleksandra Storchai on printed patterns](<https://honchar.org.ua/events/lektsiya-pro-brokarivsku-vyshyvku-oleksandra-storchaj-i535>) — Circulation of printed designs

<a id="zhubrovychi"></a>

## Zhubrovychi shirts with woven hems

[`zhubrovychi`](../src/ManagedCode.Vizerunok/patterns/zhubrovychi/pattern.json) · Zhubrovychi, former Olevsk district, Zhytomyr oblast [2](<https://kyiv.ua.museum-digital.org/object/2596>) [3](<https://kyiv.ua.museum-digital.org/object/2597>)

**Earliest evidence** — Open Chest dates both shirts to the late 19th or early 20th century. [2](<https://kyiv.ua.museum-digital.org/object/2596>) [3](<https://kyiv.ua.museum-digital.org/object/2597>)

The record for KVS1188 lists diamonds, crosses, waves and grapes. The second record describes geometric ornament. [2](<https://kyiv.ua.museum-digital.org/object/2596>) [3](<https://kyiv.ua.museum-digital.org/object/2597>)

**Technique** — The sleeves are embroidered. The hem bands are woven into homespun linen. [2](<https://kyiv.ua.museum-digital.org/object/2596>) [3](<https://kyiv.ua.museum-digital.org/object/2597>)

**Use** — A broad sleeve field contrasts with the narrow band at the hem. [2](<https://kyiv.ua.museum-digital.org/object/2596>) [3](<https://kyiv.ua.museum-digital.org/object/2597>)

**Colours** — KVS1188 has red and black hem stripes of unequal width. [2](<https://kyiv.ua.museum-digital.org/object/2596>) [3](<https://kyiv.ua.museum-digital.org/object/2597>)

**Our composition** — parallel bands or a repeating field. [2](<https://kyiv.ua.museum-digital.org/object/2596>) [3](<https://kyiv.ua.museum-digital.org/object/2597>)

### Motifs

- [01 · transcription](../src/ManagedCode.Vizerunok/patterns/zhubrovychi/motifs/01.json) — Unnamed. Woman’s shirt hem, main unit of band. [3](<https://kyiv.ua.museum-digital.org/object/2597>) · Zhubrovychi, former Olevsk district, Zhytomyr oblast, Central Polissia, late 19th to early 20th century
- [02 · transcription](../src/ManagedCode.Vizerunok/patterns/zhubrovychi/motifs/02.json) — Unnamed. Woman’s shirt hem, three projections on band edge. [3](<https://kyiv.ua.museum-digital.org/object/2597>) · Zhubrovychi, former Olevsk district, Zhytomyr oblast, Central Polissia, late 19th to early 20th century
- [03 · transcription](../src/ManagedCode.Vizerunok/patterns/zhubrovychi/motifs/03.json) — Unnamed. Woman’s shirt hem, unequal woven stripes. [2](<https://kyiv.ua.museum-digital.org/object/2596>) · Zhubrovychi, former Olevsk district, Zhytomyr oblast, Central Polissia, late 19th to early 20th century
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/zhubrovychi/motifs/04.json) — Unnamed. Woman’s sleeve, lozenge to right of intersection. [3](<https://kyiv.ua.museum-digital.org/object/2597>) · Zhubrovychi, former Olevsk district, Zhytomyr oblast, Central Polissia, late 19th to early 20th century
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/zhubrovychi/motifs/05.json) — Unnamed. Crown of the embroidered sleeve band. [2](<https://kyiv.ua.museum-digital.org/object/2596>) · Zhubrovychi, former Olevsk district, Zhytomyr oblast, Central Polissia, late 19th to early 20th century

### Sources

1. [Ukrainian embroidery](<https://uk.wikipedia.org/wiki/%D0%A3%D0%BA%D1%80%D0%B0%D1%97%D0%BD%D1%81%D1%8C%D0%BA%D0%B0_%D0%B2%D0%B8%D1%88%D0%B8%D0%B2%D0%BA%D0%B0>) — Further reading
2. [Open Chest collection · KVS1188](<https://kyiv.ua.museum-digital.org/object/2596>) — Sleeve and woven hem
3. [Open Chest collection · KVS1189](<https://kyiv.ua.museum-digital.org/object/2597>) — Sleeve and woven hem

<a id="zolotonosha"></a>

## Red tree rushnyky of Zolotonosha

[`zolotonosha`](../src/ManagedCode.Vizerunok/patterns/zolotonosha/pattern.json) · Zolotonosha, Cherkasy oblast [2](<https://honchar.org.ua/collections/detail/1647>)

**Earliest evidence** — The museum dates the Zolotonosha rushnyk KN-681 to the late 19th century. [2](<https://honchar.org.ua/collections/detail/1647>)

KN-681 comes from the town. The second towel, KN-677, comes from Veremiivka in the district. [2](<https://honchar.org.ua/collections/detail/1647>) [3](<https://honchar.org.ua/collections/detail/1639>)

**Technique** — Cotton thread fills the shapes with rushnyk stitches on hemp cloth. [2](<https://honchar.org.ua/collections/detail/1647>)

**Use** — The central stem rises between two narrow flowering borders. [2](<https://honchar.org.ua/collections/detail/1647>)

**Colours** — Red thread on light hemp. [2](<https://honchar.org.ua/collections/detail/1647>)

**Our composition** — pairs along an axis or parallel bands. [2](<https://honchar.org.ua/collections/detail/1647>)

### Motifs

- [01 · transcription](../src/ManagedCode.Vizerunok/patterns/zolotonosha/motifs/01.json) — Unnamed. Ritual towel, leaf and cluster. [2](<https://honchar.org.ua/collections/detail/1647>) · Zolotonosha, Zolotonosha district, Cherkasy oblast, Middle Dnipro, late 19th century
- [02 · transcription](../src/ManagedCode.Vizerunok/patterns/zolotonosha/motifs/02.json) — Unnamed. Ritual towel, upper flower with open centre. [2](<https://honchar.org.ua/collections/detail/1647>) · Zolotonosha, Zolotonosha district, Cherkasy oblast, Middle Dnipro, late 19th century
- [03 · transcription](../src/ManagedCode.Vizerunok/patterns/zolotonosha/motifs/03.json) — Unnamed. Ritual towel, flower to left of stem. [2](<https://honchar.org.ua/collections/detail/1647>) · Zolotonosha, Zolotonosha district, Cherkasy oblast, Middle Dnipro, late 19th century
- [04 · transcription](../src/ManagedCode.Vizerunok/patterns/zolotonosha/motifs/04.json) — Unnamed. The little pot at the foot of the tree. [2](<https://honchar.org.ua/collections/detail/1647>) · Zolotonosha, Zolotonosha district, Cherkasy oblast, Middle Dnipro, late 19th century
- [05 · transcription](../src/ManagedCode.Vizerunok/patterns/zolotonosha/motifs/05.json) — Unnamed. Four petals along the left edge. [2](<https://honchar.org.ua/collections/detail/1647>) · Zolotonosha, Zolotonosha district, Cherkasy oblast, Middle Dnipro, late 19th century

### Sources

1. [Rushnyk](<https://uk.wikipedia.org/wiki/%D0%A0%D1%83%D1%88%D0%BD%D0%B8%D0%BA>) — Further reading
2. [Ivan Honchar Museum · KN-681](<https://honchar.org.ua/collections/detail/1647>) — Tree, pot and grapevine
3. [Ivan Honchar Museum · KN-677](<https://honchar.org.ua/collections/detail/1639>) — Veremiivka towel
