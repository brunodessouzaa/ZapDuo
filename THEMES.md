# ZapDuo Theme Studio — 2.2.0

## Uso

- **Exibir → Personalizar WhatsApp — Theme Studio**, ou **Configurações → Aparência**, ou botão direito sobre a conta.
- **Herdado** (padrão de migração): mantém o CSS Fluent global e o CSS individual anterior. Os controles de personalização novos ficam desativados; o CSS individual pode continuar sendo editado.
- **Original**: remove o CSS de aparência do ZapDuo, sem apagar o CSS individual salvo. A Privacidade Visual continua independente. A preferência de esquema de cor anterior é restaurada.
- **Fluent Light, Fluent Dark, AMOLED, Nord, Catppuccin**: paletas experimentais incluídas no executável. O perfil WebView2 recebe uma preferência de cor clara/escura enquanto um desses temas estiver selecionado. Se o WhatsApp escolher explicitamente outra aparência, alguns elementos podem continuar usando-a. Se necessário, selecione tema automático nas configurações do WhatsApp.
- **Personalizado**: usa a paleta original da página mais os ajustes visuais e o CSS individual. Cor, fonte, raio, lista compacta e barras de rolagem são independentes por conta nos novos temas.
- **Salvar e aplicar**: grava as escolhas no config.json existente e atualiza somente a conta selecionada, se carregada, sem forçar recarregamento. Contas descarregadas recebem o estilo na próxima abertura. Cancelar não altera as preferências.
- **Restaurar original**: escolhe Original e redefine os controles visuais no editor; confirme em Salvar e aplicar. O texto CSS anterior fica guardado, inativo.
- **Importar CSS**: seleciona Personalizado e carrega o texto para revisão. O CSS só é ativado após salvar. **Exportar tema** salva a folha CSS composta, não o perfil da conta (não inclui cookies, credenciais, conversas nem preferências do esquema de cor). Importar o CSS exportado reproduz as regras, não os valores dos controles do editor.

## Contribuição de temas

Os cinco presets originais do ZapDuo estão em `Assets/Themes/`, incorporados como recursos do assembly. Não são cópias de temas de outros projetos. Nord e Catppuccin são nomes de paletas inspiradoras; não implicam vínculo oficial. Para um novo tema, crie uma folha CSS local, sem scripts ou recursos externos. Evite seletores amplos, classes ofuscadas, filtros, animações contínuas, fontes remotas e elementos de sobreposição. Dê preferência a seletores semânticos e variáveis de cores. Teste na lista de conversas, painel de conversa, pesquisa, chamadas, anexos, diálogos e ambos os esquemas de cor.

O editor limita novos CSS a 64 mil caracteres e rejeita escapes, importações, funções não permitidas (incluindo `url()` e `image-set()`) e filtros. É uma política conservadora, não um sandbox/validador CSS completo. Use arquivos confiáveis: mesmo CSS local pode ocultar ou modificar controles. CSS antigo permanece compatível em Herdado, sem revalidação até ser editado. Não importe CSS que contenha dados pessoais. Não há importação de JavaScript.

A Privacidade Visual usa sua própria folha de estilos. O estilo personalizado fica antes dela; no modo apresentação, CSS individual arbitrário é suspenso enquanto as paletas integradas continuam ativas. A privacidade é visual e pode falhar se o WhatsApp alterar o DOM; não substitui proteção contra gravação/captura de tela. A prévia do editor é ilustrativa, desenhada com Windows Forms, e não executa CSS arbitrário nem carrega um navegador adicional.

## Recursos

Nenhuma dependência, timer, serviço, processo ou WebView adicional. O estilo é aplicado nos eventos de navegação e salvamento usando um elemento `style` por conta (separado da privacidade). Os seletores e variáveis são experimentais e podem deixar de funcionar após uma atualização do WhatsApp Web. O consumo real e a aparência devem ser medidos no Windows antes da distribuição.

Os temas originais do ZapDuo seguem a licença GPL v3 do projeto. Direitos de terceiros permanecem sob seus próprios termos; consulte COPYRIGHT.md e THIRD-PARTY-NOTICES.txt.
