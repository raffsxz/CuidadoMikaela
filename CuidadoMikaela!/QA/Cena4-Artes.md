# Artes da Cena4

Geradas com a ferramenta integrada ImageGen, usando o bowl existente como referência visual. As imagens originais têm transparência e ficam preservadas; os arquivos `*Sprite.asset` apenas definem o recorte de importação no Unity. Fundo, caderno, fonte Chewy, bowl e massa foram reutilizados do projeto.

Arquivos finais:
- `Assets/Cena4/Artes/Forno.png`
- `Assets/Cena4/Artes/Forma.png`
- `Assets/Cena4/Artes/Macaron.png`

## Prompt do forno

Use case: stylized-concept. Asset type: single transparent 2D Unity game sprite. Generate ONE small countertop pastry oven, front view with a slight view of its top and right side. STRICT style matching reference images 1 and 2 (pink bowl and pink ingredient bowl): simple softly illustrated pastel game clipart, muted blush pink #efb0c6 body, light pink #f9d5e2 highlights, restrained mauve thin outlines, simple flat layered shaded areas, matte finish, gentle imperfect illustrated edges. Door CLOSED with wide dark muted brown/plum rectangular glass window in the lower 2/3, simple horizontal cream-pink handle, two little round knobs on upper fascia, two tiny feet. Through the glass, only a dark empty oven interior, one thin shelf line. Friendly compact rectangular oven, no stove burners. Transparent surroundings. Entire object fits generously inside image; isolated sprite with no floor/background/shadow outside its silhouette. No lettering, logos, face, sparkles, clutter, glossy 3D render, photo texture or hyperdetail. Match the restrained existing game art, don't add decorative flowers. References are style references only, do not reproduce bowl. Need alpha transparency.

Referências: `Assets/Cena3/Artes/PoteVazio.png`, `Assets/Cena3/Artes/Ovo.png`.

## Prompt da forma

Use case: stylized-concept. Asset: ONE transparent 2D Unity game sprite, an EMPTY shallow rectangular macaron baking tray viewed from slightly above at a friendly front 3/4 angle. Horizontal landscape tray, rounded corners and raised rim, pale muted blush pink with mauve soft contour and a pastel cream parchment sheet, EMPTY parchment (no dough or food). Very simple flat illustrated shapes with only 2-3 pastel shade bands, matte minimal game clipart. Match reference1 pink bowl's illustrated thin contour, restrained blush palette, simple highlights. No 3D/photo gloss, no complex textures, no words, no ornaments, no handles, no surrounding floor or props. Center a complete wide tray in image with generous transparent margins. Crisp silhouette and transparent background. Style reference image only, don't reproduce bowl.

Referência: `Assets/Cena3/Artes/PoteVazio.png`.

## Prompt do macaron

Use case: stylized-concept. Asset: ONE beautiful finished pink French macaron for a pastel cooking 2D Unity game, transparent background. Reference1 is existing game's pink bowl: STRICTLY match its simple restrained flat illustrated style, soft blush palette and thin mauve contours, broad simple shaded shapes. Reference2 is a tray generated to match it: match softness. Subject single complete round macaron viewed front with its top slightly visible, pale strawberry pink domed top shell, tiny softly scalloped macaron feet, cream vanilla filling, bottom pink shell. Charming delicious pastry, clean silhouette, gentle asymmetry like a designed cooking game illustration. Simplified details and 2-3 shading bands; tiny subtle texture only along frilled feet. No faces, no sparkles, no glitter, no flowers, no ribbon, no icing decorations, no crumbs, no words, no plate, no shadows or floor outside pastry. Avoid photorealism, shiny 3D or heavy gradients, overly intricate textures. Entire macaron centered with some transparent margin; wide horizontal object about 1.45 times wider than tall. Genuine alpha transparency, polished sprite that belongs with references. References are STYLE only, do not reproduce bowl/tray.

Referências: `Assets/Cena3/Artes/PoteVazio.png`, imagem gerada da forma, posteriormente salva em `Assets/Cena4/Artes/Forma.png`.

## Conferência

Menu do Unity: `Mikaela > Testar Cena4`.
Relatório: `QA/Cena4-resultado.txt`.
Capturas: `Cena4-inicio.png`, `Cena4-forma.png`, `Cena4-qte.png`, `Cena4-pronta.png`, `Cena5-chegada.png`.
Cena5 criada como tela de chegada para a etapa de entrega; não implementa ainda uma nova interação com a cliente.
