ZAPDUO 2.5.0 — SMART MEMORY EDITION
Código original: GNU GPL v3. Consulte LICENSE, COPYRIGHT.md, THIRD-PARTY-NOTICES.txt e docs/PUBLICACAO.md.
Consulte SMART-MEMORY.md e TESTES-2.5.txt para novidades, compilação e validação.

HISTÓRICO E ORIENTAÇÕES — Windows x64

ATUALIZAÇÃO
1. Saia do ZapDuo antigo pela bandeja > Sair.
2. Opcional: com o aplicativo fechado, faça uma cópia privada de %LOCALAPPDATA%\ZapDuo ou, antes da primeira migração, %LOCALAPPDATA%\MultiZap. Não compartilhe essa pasta, pois contém sessões autenticadas.
3. Extraia o ZIP em uma pasta nova, por exemplo C:\ZapDuo-1.2.
4. Execute Compilar.bat. Requer .NET 10 SDK e acesso à internet para restaurar dependências.
5. Execute Instalar.bat ou abra dist\ZapDuo.exe. O WebView2 Runtime precisa estar instalado.
6. A versão migra a pasta instalada antiga para %LOCALAPPDATA%\ZapDuo quando necessário. Não apague os arquivos de configuração e perfis. Consulte MIGRACAO-DADOS.txt.
7. Opcional: instale Inno Setup e execute Gerar-installer.bat para criar o instalador.

NOVIDADES
- Carregamento sob demanda por padrão: somente a conta selecionada é aberta inicialmente. Desative em Configurações > Desempenho para carregar todas na próxima abertura.
- Botão direito na conta > Descarregar da memória: encerra a visualização inativa sem apagar o perfil. Contas descarregadas ou ainda não abertas não recebem alertas até serem reabertas.
- A barra inferior e Diagnóstico exibem a RAM do processo principal, sem incluir subprocessos WebView2. Para o consumo total, use o Gerenciador de Tarefas do Windows.
- Menu lateral compacto persistente, iniciais, ordenação por menu de contexto, última conta utilizada.
- Lado a lado: arraste o divisor; botão direito > Abrir na segunda tela escolhe a conta. A proporção e a última segunda conta são lembradas.
- Downloads: botão direito > Pasta de downloads ou Abrir pasta de downloads. Cada conta possui uma pasta padrão exclusiva em Downloads\ZapDuo\ID.
- Configurações em abas: Aparência, Notificações, Desempenho e Geral.
- Efeito Mica via DWM quando suportado pelo Windows; a área opaca mantém as cores anteriores. Barra de título nativa, não personalizada.
- Inicialização silenciosa na bandeja; instância única já existente mantida.
- Diagnóstico com registro local de falhas, limitado por rotação aproximada de 1 MB. Não registra mensagens nem conteúdo de chats.
- Falha do processo de navegador: selecione a conta novamente para recriar a visualização.
- Indicador de conversas não lidas pelo título do WhatsApp Web e total no texto da bandeja. Depende do comportamento do WhatsApp; não é contagem garantida de mensagens.
- Ícones e CSS da versão 1.1 preservados.

LIMITAÇÕES
Não compilado nem executado em Windows no ambiente de criação. Teste login, downloads, divisão de tela, alertas, inicialização e aparência. Avatares reais, arrastar contas, central de comandos, suspensão automática, contador sobreposto à barra de tarefas e barra de título customizada não estão nesta versão. Não inclui atualização automática. O efeito Mica depende do sistema e pode ser discreto ou invisível devido às superfícies opacas. Não há garantia de manutenção dos logins pelo serviço externo.

VERSÃO 1.4 — inclui recursos de 1.3 e 1.4
Alertas: histórico temporário, sem conteúdo de mensagens; depende do título do WhatsApp Web.
Configurações > Notificações: modo não perturbe.
Configurações > Desempenho: suspensão automática opcional de contas ocultas (0 desativa). Contas suspensas não recebem alertas; não habilite durante downloads.
Menu de contexto da conta: foto local. Arraste com o botão do meio para reorganizar.
Respostas: editor local, seleção e cópia manual. Número: abre conversa na conta ativa.
Configurações > Privacidade: PIN de seis ou mais dígitos, armazenado como hash PBKDF2 com salt. Bloquear oculta a janela; proteção de interface, não criptografia de sessões nem proteção contra acesso aos arquivos locais. Não há recuperação automática do PIN.
Atualizações automáticas, avatar remoto, contador na barra de tarefas e barra de título personalizada não incluídos.
Compilação e execução Windows ainda não verificadas.

VERSÃO 1.5.4 — exclusiva para WhatsApp
- Diagnóstico soma working sets dos processos WebView2 dos perfis carregados, sem duplicar PIDs. Não é memória privada; páginas compartilhadas podem ser contadas mais de uma vez. Processos encerrados ou indisponíveis podem ficar de fora.
- Contador na barra de tarefas: Configurações > Notificações. Depende do título do WhatsApp e das opções do Windows; apenas contas carregadas. Clique no alerta da bandeja para abrir a última conta notificada.
- Bloqueio por inatividade do Windows: Configurações > Privacidade. Configure primeiro o PIN. Zero desativa; padrão zero. Bloqueia a interface, não criptografa os perfis. Diálogos abertos adiam o bloqueio.
- Exportar preferências: Configurações > Geral. JSON de referência, sem sessões/PIN/respostas rápidas/caminhos; não há importação automática. Pode conter nomes e CSS.
- Sobre / atualizações: instalação manual; nenhum servidor configurado.
- Windows Hello, foto automática e notificações toast não estão incluídos.
- Feche completamente pela bandeja, extraia em nova pasta, execute Compilar.bat e Instalar.bat. Preserve %LOCALAPPDATA%\ZapDuo (ou a pasta antiga antes da migração). Faça backup local com o aplicativo fechado e não compartilhe a pasta de sessões.
- Código revisado estaticamente; compilação e testes em Windows pendentes.

VERSÃO 1.5.4
Avatares de 44 px, barra lateral recolhida com ícone ZapDuo clicável, tooltips personalizados e badge compacto. Clique na marca para expandir/recolher. O contador representa conversas não lidas de contas carregadas. Compilação e teste visual no Windows necessários.

VERSÃO 1.5.4 — Correção WFO1000 nas cinco propriedades do FluentButton.

VERSÃO 1.5.4
- Marca recolhida alinhada com os avatares (44 px); botão Lado a lado centralizado em seu espaço.
- Menus de texto e de contexto com renderização própria, destaque arredondado e tema claro/escuro.
- Botão direito na conta > Foto do perfil > Enviar foto do computador / Usar foto do WhatsApp / Usar iniciais.
- Foto automática: tentativa de leitura somente do botão de perfil próprio na sessão WebView2, com atualização periódica a cada 5 minutos enquanto a conta estiver carregada. Depende do DOM e das permissões de imagem do WhatsApp Web. Se falhar, mantém a foto anterior ou iniciais; use o upload local. Não altera a foto no WhatsApp.
- Compilação e testes Windows pendentes.

VERSÃO 1.5.6
- Nova identidade visual: dois painéis verdes de conversa, conforme a prévia aprovada. PNG transparente e ICO com 7 tamanhos.
- Mesmo ícone no executável, instalador, atalhos, bandeja e barra lateral recolhida; contador de não lidas preservado.
- Sem alterações nas sessões, configurações ou funcionalidades. Compilação e testes no Windows pendentes.

VERSÃO 1.5.6: ícone baseado no SVG fornecido, PNG incorporado para a barra lateral, escala proporcional e centralizada.

VERSÃO 1.5.7
- Exibir > Sobre o ZapDuo: janela temática com logo proporcional, versão do assembly, data UTC de compilação, arquitetura, .NET e WebView2, novidades, privacidade, componentes e cópia de dados técnicos.
- Desenvolvimento e metadados do executável/instalador: Bruno de Souza.
- Remoção direcionada da referência WebView2.Wpf antes da resolução de assemblies para tratar MSB3277, sem ocultar o aviso. Validação no Windows necessária.
- Atualização manual; não existe servidor de atualização. Preserve %LOCALAPPDATA%\ZapDuo (ou a pasta antiga antes da migração).


VERSÃO 1.6.0 — COMPATIBILIDADE
Windows 11 x64 recomendado. Windows 10 22H2 x64: testado pelo responsável pelo projeto; o suporte oficial do .NET 10 é limitado a determinadas edições LTSC/Enterprise. Mica somente a partir do Windows 11 build 22621; nos demais sistemas, tema sólido. Ao iniciar, o aplicativo verifica o WebView2 e oferece abrir a página oficial caso indisponível. Não instala dependências silenciosamente. Sobre e Diagnóstico mostram o sistema e build. DPI PerMonitorV2 habilitado; testar escalas 100%, 125% e 150%. Preserve %LOCALAPPDATA%\ZapDuo (ou a pasta antiga antes da migração). Compilação e execução no Windows ainda não validadas.

DISTRIBUICAO 1.6.0
Instale SDK .NET 10 x64 e Inno Setup 6 atualizado no computador de desenvolvimento.
Execute Gerar-Distribuicao.bat. Publique somente os dois arquivos da pasta distribuicao.
Setup: runtime desktop compartilhado, instala requisitos ausentes com assinatura Microsoft validada; .NET requer UAC.
Portable: runtime integrado, Data local, WebView2 separado; Verificar-Requisitos.bat instala WebView2 se necessario.
Nao publique o codigo-fonte. Windows 10 e Windows 11. Teste ambos os pacotes antes de distribuir.


ZAPDUO 1.6.0 — nova identidade. Feche o MultiZap antigo antes de instalar. Na época, o diretório de dados instalado permanecia %LOCALAPPDATA%\MultiZap. A revisão 2.5.0 migra esse diretório para ZapDuo. A versão portátil mantém Data. Remova atalhos antigos e desative a inicialização automática do MultiZap antigo antes de atualizar. Não exclua os perfis. Publique apenas os arquivos de distribuicao, não o fonte.

VERSÃO 1.7.0 — Janela Sobre compacta (440 x 350 a 96 DPI), dados técnicos em janela secundária, histórico e privacidade preservados. Execute Gerar-Distribuicao.bat para gerar o instalador e ZIP portátil 1.7.0.

VERSÃO 1.7.0 — PERFORMANCE E SEGURANÇA
Configurações > Desempenho: Alto desempenho (sem descarregamento automático), Equilibrado (memória baixa nas contas ocultas), Economia máxima (descarrega contas ocultas após 10 min se não houver prazo configurado). O carregamento sob demanda permanece independente. Contas descarregadas não recebem alertas. A limpeza usa apenas DiskCache das contas carregadas. A política de memória é uma sugestão ao WebView2, não uma garantia de redução. Em Privacidade, confirmação de links externos e bloqueio junto ao Windows, com PIN configurado. Permissões web diferentes de notificações são negadas (chamadas e microfone podem ficar indisponíveis). PIN recebe atraso progressivo em memória; reiniciar o processo reinicia o contador. Perfis antigos mantidos. Ambiente compartilhado, DPAPI e assinatura digital não incluídos nesta versão. Testar no Windows antes de distribuir.

VERSÃO 1.7.1 — Removida a importação automática de fotos do WhatsApp e suas verificações periódicas. Mantidos upload local e iniciais. Contas anteriormente configuradas para foto automática voltam à foto local, se houver, ou às iniciais. Arquivos antigos e sessões não são apagados. Compile com Compilar.bat ou Gerar-Distribuicao.bat. Teste no Windows.

VERSÃO 1.7.2 — Restauração em janela normal ao sair da bandeja, preservação das dimensões, ícone branco no tema escuro, diálogos com espaçamento e botões destacados, redução de invalidações redundantes. Ícone verde mantido na bandeja para contraste independente do tema do Windows. Sem mudanças em sessões ou permissões. Testar compilação e DPI no Windows.

VERSÃO 1.7.3 — Símbolo adaptativo ao lado do nome ZapDuo na barra lateral expandida. Barra recolhida mantém apenas o símbolo. Reutiliza as imagens existentes.

VERSÃO 1.7.5 — Ferramentas > Privacidade visual. Opções independentes, salvas localmente, aplicadas a todas as contas. Modo geral ativado por padrão, sem nenhum desfoque selecionado. Na primeira execução desta atualização, somente as preferências de privacidade visual são redefinidas; depois, as escolhas são preservadas. Desfoque CSS sem temporizadores; não é mecanismo de segurança contra cópia, captura ou alterações da interface do WhatsApp. Teste os seletores nas versões atuais do WhatsApp Web.

VERSÃO 1.7.6 — Boas-vindas com convite voluntário para apoiar o projeto por Pix. Exibido uma única vez no primeiro uso de um perfil instalado novo, não em atualizações com perfil existente nem na edição portátil. Fechar ou continuar dispensa o convite definitivamente enquanto os dados locais forem preservados. Se iniciar na bandeja, aparece ao abrir a janela. Sem rede ou dependências adicionais. Testar no Windows: instalação nova, fechar pelo X, reiniciar, atualização com perfil existente, tema claro/escuro, copiar Pix e início na bandeja.

VERSÃO 1.8.0 — Contas fixadas e cores das iniciais, arrastar com botão esquerdo dentro do mesmo grupo, restauração da tela dividida, respostas rápidas pesquisáveis por título/categoria/texto, contatos favoritos locais, modo foco (Exibir), privacidade visual com três intensidades e revelação opcional ao passar o mouse. Atalhos Ctrl+Shift+F/P na interface nativa (o WebView pode interceptar atalhos). Backup local config.json.bak contém configurações privadas; não compartilhe. Testar no Windows antes de distribuir. Sem novas dependências.

VERSÃO 1.9.0 — PERFORMANCE
Novas contas usam perfis isolados no diretório SharedProfiles, com ambiente WebView2 compartilhado. Contas existentes mantêm Profiles/<id>; nenhuma migração automática. Não volte à versão anterior para acessar contas novas sem considerar que ela não reconhece SharedProfiles. Faça backup com o app fechado.
Modo equilibrado aplica Low a contas ocultas e ao minimizar. Alto desempenho mantém Normal. Economia máxima descarrega contas não exibidas após 10 minutos por padrão (ou intervalo configurado), sem alertas até reabrir; downloads ativos são protegidos. Diagnóstico de RAM atualizado apenas quando a janela está visível, a cada minuto. Inicialização sob demanda e carregamento progressivo preservados.
Validação necessária em Windows: compilar, abrir perfis legados e novos, alternar contas, testar notificações, download, bandeja, tela dividida, PIN, medir RAM com os processos WebView2. Não há percentual de economia medido.


Ajuste de icones do Windows (1.9.0): o icone da janela/barra de tarefas e da bandeja segue SystemUsesLightTheme, independentemente do tema interno. Usa o icone verde no modo claro e branco no escuro. Atualizacao por mensagens do Windows e pela verificacao existente de 30 segundos. Atalhos e icones fixados com o aplicativo fechado continuam usando o icone estatico do executavel.

1.9.1 — Prioridade inteligente
A segunda conta por padrão é trabalho; escolha outra em Configurações > Desempenho. As duas contas protegidas são carregadas na abertura e não descarregadas automaticamente. Atividade recente de trabalho tem preferência; áudio em andamento recebe proteção independente. A conta visível permanece normal. Não há troca automática da tela nem roubo de foco. Câmera e microfone são opt-in; o suporte real a chamadas depende do WhatsApp Web e do runtime. Áudio e notificações são sinais aproximados, não uma API de estado de chamadas. Não há garantia de detecção de chamadas silenciosas. RAM do Windows e prioridade aparecem no diagnóstico.


1.9.2 — Duo Connect
Logo 2 (fundo claro) no tema interno escuro; logo 3 (fundo escuro) no tema interno claro. Logo 3 fixa no executável, instalador, janela principal, barra de tarefas e bandeja, inclusive como base dos alertas. Substitui a adaptação dos ícones do Windows da 1.9.0. Sem novas dependências; prioridades e perfis preservados. Testar no Windows com Compilar.bat ou Gerar-Distribuicao.bat.


1.9.3 — Permissões de dispositivos
Segurança > Permissões de câmera e microfone (também no menu da conta).
Escolha Perguntar, Permitir ou Bloquear por dispositivo e conta.
Permissões antigas do WebView2 são redefinidas sem apagar sessões.
Ao salvar, confirme o recarregamento da conta. Encerre chamadas antes.
O Windows também precisa permitir acesso de aplicativos desktop aos dispositivos.
Chamadas dependem do suporte do WhatsApp Web; validar no Windows.

2.0.0 — Smart Performance e interface
- Economia adaptativa com histerese: níveis 60/75/85% de RAM; prioridade a telas visíveis, atividade, áudio detectado e downloads. No nível crítico, contas extras podem ser descarregadas após 5 minutos. As duas principais continuam protegidas. Contas descarregadas não notificam. Chamadas sem áudio detectável não são garantidamente reconhecidas.
- Inicialização serial: conta selecionada, segunda tela e contas prioritárias; contas extras conforme preferências. Atualização de contadores agrupada e verificações espaçadas na bandeja.
- Recuperação de falhas do browser e renderer por recriação, mantendo perfil; até 3 tentativas em 5 minutos (2/4/8 s). Se falhar, selecione a conta manualmente. Uma falha do browser compartilhado pode interromper várias contas.
- Tema Sistema/Claro/Escuro. Perfis anteriores mantêm a preferência existente; instalações novas usam Sistema. Ícone de shell fixo conforme identidade da versão anterior.
- Barra lateral de três larguras, indicadores de estado, seleção primária/secundária diferenciada, menus nativos.
- Divisão vertical ou horizontal, proporções fixas e inversão de posição.
- Central de desempenho: RAM aproximada, CPU do aplicativo, pressão do Windows, contas e recuperações.
- Atalhos globais opcionais Ctrl+Alt+F1 a F11; padrão F9 abrir/ocultar, F10 alternar conta, F11 alternar divisão. Respeitam bloqueio, janela modal e conflitos do Windows.
- Alertas nativos via NotifyIcon do Windows, com opção por conta; não são toasts WinRT com histórico/ações independentes. Windows controla exibição. O clique abre o último alerta do ZapDuo.
- Central de permissões por conta: câmera e microfone, atalhos de privacidade do Windows. Recarregar pode interromper chamadas.
- Portable: Gerar-Portable.bat (autocontido, sem Inno Setup), Gerar-Portable-Lite.bat (menor, exige .NET Desktop Runtime 10). Bibliotecas nativas adjacentes, não compactadas no executável. Ambos preservam Data e desabilitam alterações de inicialização automática.
- Na versão 2.0, foram mantidos o caminho antigo, AppId e perfis WebView2. Na revisão 2.5.0, o diretório raiz é migrado; os perfis não são convertidos.
- Verificar TESTES-2.0.txt antes de distribuir. Código-fonte não compilado no ambiente de geração (sem SDK .NET/Windows).

2.0.1 — Correção de compilação
- Unifica WndProc da janela principal, mantendo mensagens da barra de tarefas e atalhos globais.
- Mantém as demais funcionalidades e os perfis existentes.
- Validação estática; compilação e testes funcionais devem ser feitos no Windows.

2.0.2 — Apoie o projeto
- Convite voluntário exibido na primeira abertura visível de um perfil novo, instalado ou portátil (inclusive Portable Lite).
- Copiar chave Pix em um clique, com confirmação e alternativa manual. Chave e destinatário originais preservados.
- Fechar, X ou Esc encerram o convite; copiar não fecha o diálogo. O estado fica em config.json e é preservado em atualizações com os dados locais.
- Perfis anteriores não recebem um novo convite. Se iniciar na bandeja, o convite fica pendente até abrir a janela.
- Nenhuma dependência adicional.

2.0.3 — Aparência do WhatsApp Web por conta
- Botão direito sobre a conta > Tema do WhatsApp, ou Exibir > Tema do WhatsApp da conta atual.
- Preferências: Automático (Windows), Claro e Escuro. Cada conta mantém sua escolha independentemente do tema do ZapDuo.
- Usa PreferredColorScheme do perfil WebView2 existente, sem mudar o motor, apagar sessões, injetar CSS de tema ou forçar recarregamento.
- No WhatsApp Web, use o tema Padrão do sistema/Automático (quando disponível). Se a página tiver tema manual, ele pode prevalecer. Atualize manualmente se necessário.


2.0.4 — Interface unificada
- Configurações com navegação lateral, cinco categorias, títulos, seções e rolagem. A opção de privacidade abre diretamente sua categoria.
- Menus e submenus com espaçamento, separadores e indicação da ação de remoção; renderer compartilhado.
- Paleta única em janelas auxiliares, temas claro/escuro, campos e botões.
- Ajustes nas centrais, permissões, atalhos, divisão de tela, respostas rápidas, favoritos, alertas e diálogo de tema do WhatsApp.
- Fontes compartilhadas nos botões e títulos; nenhum novo pacote NuGet, WebView, timer ou processo.
- Perfis, opções salvas e mecanismo de desempenho da versão anterior mantidos.
- Compilação e aparência real precisam ser validadas no Windows 10/11.

2.1.0 — Produtividade e economia
- Busca por categoria/conteúdo em Configurações; interruptores desenhados em WinForms.
- Modo expediente por conta, silêncio temporário e perfis predefinidos.
- Menu da bandeja sob demanda, tela cheia, modo apresentação (desfoque não garante privacidade), memória de posição da janela.
- Economia em segundo plano e na bateria; monitor heurístico da memória privada do processo; recuperação limitada de navegação.
- Proteção de saída quando áudio recente/download detectados; não garante detecção de toda chamada.
- Restauração seletiva de preferências, sem tocar em sessões ou credenciais.
- Central de atualizações configurável; consulte ATUALIZACOES-2.1.txt. Sem URL oficial pré-configurada.
- Consulte TESTES-2.1.txt antes de distribuir. Não houve build/teste em Windows no ambiente de edição.

2.1.1 — Privacidade visual
- Revelação automática ao passar o mouse sobre itens desfocados; o desfoque retorna ao sair.
- Não há opção separada de revelação; a preferência antiga é ignorada. As categorias, intensidade e ativação geral são preservadas.
- Modo apresentação mantém o desfoque durante o hover.
- CSS aplicado a todas as contas, sem temporizador ou processo adicional.


2.2.0 — Theme Studio
Acesse Exibir > Personalizar WhatsApp — Theme Studio, Configurações > Aparência ou clique com botão direito na conta.
Temas por conta: Herdado, Original, Fluent Light, Fluent Dark, AMOLED, Nord, Catppuccin e Personalizado. Consulte THEMES.md e TESTES-2.2.txt.


2.3.0 — Interface multilíngue: Português (Brasil), English, Español. Consulte IDIOMAS.md e TESTES-2.3.txt.

2.3.1 — Idioma no instalador e no primeiro uso portátil. Consulte IDIOMAS.md e TESTES-2.3.1.txt.

2.4.0 — Deutsch e Italiano no instalador, primeiro uso portátil e configurações. Consulte IDIOMAS.md e TESTES-2.4.txt.
