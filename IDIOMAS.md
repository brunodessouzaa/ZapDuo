# ZapDuo 2.5.0 — Interface multilíngue

- Português (Brasil): textos originais, sem catálogo adicional.
- English: en-US.
- Español: es-ES.
- Deutsch: de-DE.
- Italiano: it-IT.

## Como alterar
Exibir → Configurações → Geral → Idioma da interface (ou Exibir → Idioma / Language). Selecione o idioma, salve, use Sair na bandeja do Windows e reabra. Fechar com X pode apenas minimizar. Nenhuma sessão é excluída e nenhuma chamada é interrompida automaticamente.

O instalador oferece Português (Brasil), English, Español, Deutsch e Italiano no início da instalação. O idioma escolhido é aplicado ao ZapDuo na próxima abertura, inclusive se o usuário não iniciar o programa ao concluir a instalação. Atualizações interativas também aplicam a escolha do instalador; atualizações silenciosas preservam preferências existentes. O instalador transmite a escolha por um valor temporário em HKCU\Software\ZapDuo, removido após salvar a configuração com sucesso.

Portable e Portable Lite exibem uma janela nativa de seleção antes de carregar as contas se não houver idioma válido salvo. O idioma do Windows é apenas uma sugestão inicial. Cancelar fecha o aplicativo sem gravar uma nova configuração. A escolha é persistida em Data/config.json. Instalações manuais sem idioma salvo também usam essa janela. Perfis já configurados não exibem a janela novamente. A versão portátil não lê a preferência do instalador.

## Tradução e contribuição
Os arquivos Assets/Languages/en-US.json, es-ES.json, de-DE.json e it-IT.json são incorporados ao executável. As chaves são os textos originais; mantenha as chaves e os marcadores {0}, {1} intactos, traduza apenas os valores. L10n.T resolve textos e L10n.F resolve mensagens parametrizadas. Apenas o catálogo ativo é carregado; não há biblioteca externa, timer ou processo extra. Preferências e IDs internos continuam com os valores originais. ComboBox usa formatação de exibição, não traduz SelectedItem.

A interface nativa do WhatsApp Web, as mensagens e nomes dos usuários não são traduzidos pelo ZapDuo. Diálogos padrão do Windows, mensagens dos instaladores de componentes Microsoft, logs técnicos, histórico antigo e documentação podem continuar no idioma original. Esta versão amplia a internacionalização para cinco idiomas; traduções residuais e encaixe visual precisam de validação no Windows.

Na versão 2.5.0, as novas configurações de memória e avisos estão disponíveis nos cinco idiomas.
