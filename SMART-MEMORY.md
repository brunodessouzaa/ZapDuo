# ZapDuo 2.5.0 — Smart Memory Edition

## Perfis de desempenho
A opção Automático seleciona Ultraleve até 4,5 GiB de RAM física reportada pelo Windows, Econômico até 9 GiB, Equilibrado abaixo de 30 GiB e Alto desempenho a partir de 30 GiB. As tolerâncias contemplam memória reservada pelo hardware. As opções manuais continuam disponíveis. Na primeira abertura após atualizar, a antiga preferência Equilibrado passa a Automático; os antigos modos explícitos Alto desempenho e Economia máxima são preservados (este último equivale a Ultraleve). A configuração e os perfis de sessão mantêm seus caminhos originais.

## Pressão de memória
A classificação usa simultaneamente a porcentagem ocupada e a memória física disponível. O pior indicador prevalece:

| Nível | Ocupação | Disponível |
| --- | --- | --- |
| Crítico | >= 92% | <= 512 MiB |
| Alto | >= 85% | <= 1024 MiB |
| Leve | >= 75% | <= 2048 MiB |
| Normal | abaixo dos anteriores | acima dos anteriores |

A subida é imediata na amostragem; a descida ocorre um nível por vez após pelo menos 45 segundos de margem estável, com limiares de recuperação distintos. Não há promessa de quantidade fixa de RAM nem ajuste de arquivo de paginação. Desativar a economia adaptativa mantém os perfis por capacidade, mas desliga a classificação de pressão.

## Contas e WebView2
- Inicialização serializada, sem criar vários controles simultaneamente; intervalo mínimo maior nos perfis menores e sob pressão. A primeira conta é a selecionada anteriormente, seguida da conta da tela dividida (se restaurada) e das contas prioritárias, se a opção de prioridade inteligente estiver ativa.
- As duas contas principais continuam protegidas contra descarregamento automático. Contas ainda não abertas **não recebem notificações**. A configuração de carregamento sob demanda continua sendo respeitada. Quando o usuário escolhe pré-carregar todas, contas extras podem aguardar a recuperação de memória; o carregamento adiado é feito gradualmente. O perfil Ultraleve exige margem adicional antes de pré-carregar extras.
- A economia usa `MemoryUsageTargetLevel.Low`, uma solicitação ao WebView2, e não força suspensão de scripts, GC, trim de working set ou encerramento de processos. A conta em primeiro plano ou com atividade recente recebe Normal. Áudio, downloads e concessão de câmera/microfone recebem proteção conservadora. Como o áudio não identifica todas as chamadas silenciosas, a concessão de captura é tratada como potencial uso de mídia durante a vida da visualização. Isso pode conservar mais RAM e causar avisos mesmo após o fim da chamada. Não há garantia de detecção de todas as chamadas ou uploads do WhatsApp Web.
- O descarregamento automático só considera contas extras inativas, explicitamente silenciadas, com câmera e microfone bloqueados, sem atividade recente e sem download ou mídia detectados. Descarregar libera o controlador, mas não apaga a sessão em disco. A reabertura depende da seleção do usuário; notificações de contas descarregadas ficam pausadas. O temporizador configurável continua disponível. O modo de alto desempenho cede à pressão crítica/alta sem descarregar contas protegidas.
- Perfis antigos isolados continuam em suas pastas. Contas novas mantêm o motor compartilhado com perfis independentes. Não há migração automática nem desativação de permissões, políticas de navegação ou sandbox.

## Interface e diagnóstico
O efeito Mica fica temporariamente inativo nos modos Ultraleve/Econômico ou sob pressão elevada, sem apagar a escolha visual do usuário. Theme Studio e privacidade visual permanecem ativos. A bandeja reduz consultas de tema e status, e alterações de título podem antecipar a leitura de contadores, sem polling rápido contínuo. Os eventos de downloads são removidos no descarte. A central mostra memória física total e disponível, modo escolhido e efetivo, working sets e memória privada comprometida dos processos identificados via WebView2. PIDs são deduplicados; working sets ainda podem duplicar páginas compartilhadas e memória privada não é sinônimo de RAM residente. O indicador de crescimento sustentado inclui o app e WebView2 e é reiniciado quando muda o conjunto de contas ou a quantidade de processos. É um sinal de investigação, não prova de vazamento.

## Compilar e testar
No Windows, com SDK .NET 10, WebView2 Runtime e Inno Setup 6:
1. Feche o ZapDuo anterior pela bandeja. Faça backup privado da pasta de dados com o app fechado; não compartilhe sessões.
2. Execute `Testar-Politica-Memoria.bat` (testes determinísticos da política).
3. Execute `Gerar-Distribuicao.bat` para gerar o instalador e o portátil.
4. Para o portátil Lite opcional, execute `Gerar-Portable-Lite.bat`.
5. Siga `TESTES-2.5.txt` em Windows 10/11. A compilação WinForms/Inno Setup e os testes do WhatsApp Web não foram executados no ambiente Linux de preparação deste pacote.

Referência: https://learn.microsoft.com/en-us/microsoft-edge/webview2/concepts/performance

## Revisão do diretório de dados
Instalações usam `%LOCALAPPDATA%\ZapDuo`. A pasta antiga é renomeada integralmente no primeiro acesso, se não houver conflito. O portátil mantém `Data`. Consulte MIGRACAO-DADOS.txt. A arquitetura dos perfis WebView2 não muda.
