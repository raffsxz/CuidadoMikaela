# Artes da cutscene

Modo: ferramenta integrada ImageGen, geração com referências locais e transparência. Imagens copiadas para o projeto, mantendo os originais gerados. Os recortes `*Sprite.asset` preservam os pixels de origem. O preto e branco da padaria é um efeito de shader em tempo real; não altera o fundo original.

Arquivo: `Assets/Cena1/ArtesCutscene/LembrancaComMae.png`
Referência: `Assets/Cena1/ArtesCena1/Design sem nome (2).png`
Prompt:
undefined

Arquivo: `Assets/Cena1/ArtesCutscene/CartaConvite.png`
Referência: `Assets/Cena1/ArtesCena1/BalaoDeFala.png`
Prompt:
undefined

Artes reutilizadas: MikaelaSemFundo.png, Design sem nome (2).png, fundo_padaria.jpeg, balcãore.jpg, Cozinha.jpg e BalaoDeFala.png de ArtesCena1. Fonte: Chewy existente. Silhueta da cliente: formas simples desenhadas em UI, sem gerar uma nova personagem.

Fluxo: Cena1 (6 falas) → abrir carta → aceitar → CenaDialogo (6 falas) → Cena2. Clique ou Espaço/Enter revela a fala inteira, depois avança. Não avança automaticamente. Ao perder a mãe há uma pausa escura de 1,15 segundo. Fades e digitação usam tempo não escalado. Menus no Unity: Mikaela/Configurar Cena1 e CenaDialogo e Mikaela/Testar Cena1 e CenaDialogo.
