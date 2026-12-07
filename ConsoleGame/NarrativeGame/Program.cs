namespace NarrativeGame;

class Program {
    static void Main() {
        if (!Console.IsOutputRedirected) Console.Clear();
        Player player = new Player();
        Dialog? current = initGame();

        while (current != null && player.GetHealth() > 0) {
            current = current.Play(player);
        }

        if (player.GetHealth() == 0) Console.WriteLine("SEI MORTO");
    }

    static Dialog initGame() {
        Character narrator = new Character("Narratore", ConsoleColor.Cyan);
        Character warrior = new Character("Guerriero del Santuario", ConsoleColor.Yellow);

        Dialog prologo = new Dialog(narrator,
            "Un tempo i draghi dominavano il mondo. Poi arrivò il fuoco. Gwyn e i suoi alleati sconfissero i draghi e iniziò l’Età del Fuoco. Ora la fiamma si sta spegnendo. Chi porta il marchio dei non morti viene rinchiuso al nord. Tu sei uno di loro.");

        // Rifugio dei Non Morti
        Dialog arenaDelRifugio = new Dialog(narrator,
            "Un cavaliere lascia cadere un corpo nella tua cella. In tasca ha la chiave. Apri la porta ed esci con la tua spada rotta. Nel cortile il Demone del Rifugio ti sbarra la strada. A sinistra c’è una porta aperta.");
        Dialog morteNelRifugio = new Dialog(narrator,
            "Colpisci il demone. La spada rotta gli lascia appena un graffio. Il suo martello ti schiaccia.");
        morteNelRifugio.SetEvent(StoryEvent.Death);
        Dialog ritrovamentoSpada = new Dialog(narrator,
            "Passi dalla porta laterale e sali le scale. Su un balcone ritrovi la tua spada. Il demone è proprio sotto di te.");
        Dialog saltoSulDemone = new Dialog(narrator,
            "Prendi la spada e salti sulla schiena del demone. Stavolta la lama entra. Il demone cade e puoi uscire dal Rifugio.");
        arenaDelRifugio.SetAnswers(
            new Answer("Affronta il demone con la spada rotta.", morteNelRifugio),
            new Answer("Esplora il bordo dell'arena.", ritrovamentoSpada)
        );
        saltoSulDemone.SetEvent(StoryEvent.TakeSword);
        ritrovamentoSpada.SetAnswers(
            new Answer("Raccogli la spada e torna dal demone.", saltoSulDemone),
            new Answer("Lascia la spada e torna nell'arena.", morteNelRifugio)
        );

        // Santuario del Legame del Fuoco
        Dialog santuario = new Dialog(narrator,
            "Un corvo gigante ti porta al Santuario del Legame del Fuoco. Un guerriero è seduto accanto al falò. Gli chiedi dove andare.");
        Dialog consiglioDelGuerriero = new Dialog(warrior,
            "Vedi quella salita? Porta alla chiesa del Borgo dei Non Morti. Lassù c’è una campana. " +
            "L’altra è nelle profondità di Lordran. Devi suonarle entrambe per aprire il cancello. " +
            "Dall’altra parte ti aspetta una prova. Se la superi, avrai dimostrato di essere degno di entrare ad Anor Londo, la città degli dèi.");
        Dialog cimitero = new Dialog(narrator,
            "Nel cimitero fai a pezzi uno scheletro. Le ossa si riattaccano. Mentre provi a colpirlo ancora, gli altri ti circondano e ti uccidono.");
        cimitero.SetEvent(StoryEvent.Death);
        Dialog segretiDelSantuario = new Dialog(narrator, "Dietro il Santuario trovi un ascensore. Poco più in là vedi un baule.");
        Dialog fantasmiDiPetiteLondo = new Dialog(narrator,
            "Scendi a Petite Londo. Sul ponte ti viene incontro un fantasma. La tua spada gli passa attraverso. Cerchi di scappare, ma un altro fantasma ti colpisce alle spalle.");
        fantasmiDiPetiteLondo.SetEvent(StoryEvent.Death);
        Dialog bauleDelleAnime = new Dialog(narrator, "Apri il baule. Dentro trovi sei anime. Le prendi e sali verso il Borgo.");
        bauleDelleAnime.SetEvent(StoryEvent.OpenChest);
        saltoSulDemone.SetNext(santuario);
        santuario.SetNext(consiglioDelGuerriero);

        // Borgo dei Non Morti
        Dialog borgoDeiNonMorti = new Dialog(narrator,
            "Nel Borgo dei Non Morti una barricata blocca la strada. Da una finestra spunta una balestra.");
        consiglioDelGuerriero.SetAnswers(
            new Answer("Scendi nelle catacombe.", cimitero),
            new Answer("Cerca passaggi e segreti.", segretiDelSantuario),
            new Answer("Prendi la salita per il Borgo.", borgoDeiNonMorti)
        );
        segretiDelSantuario.SetAnswers(
            new Answer("Scendi con l'ascensore.", fantasmiDiPetiteLondo),
            new Answer("Apri il baule.", bauleDelleAnime),
            new Answer("Lascia tutto e sali al Borgo.", borgoDeiNonMorti)
        );
        bauleDelleAnime.SetNext(borgoDeiNonMorti);
        Dialog avanzataCauta = new Dialog(narrator,
            "Cammini lungo il muro e schivi il primo colpo. Un non morto ti ferisce al fianco. Perdi 20 punti vita, ma riesci a battere lui e il balestriere.");
        avanzataCauta.SetEvent(StoryEvent.CarefulAmbush);
        Dialog caricaAllaBarricata = new Dialog(narrator,
            "Salti la barricata. Un dardo ti colpisce alla spalla e altri due non morti ti saltano addosso. Li batti, ma perdi 50 punti vita.");
        caricaAllaBarricata.SetEvent(StoryEvent.RushAmbush);
        borgoDeiNonMorti.SetAnswers(
            new Answer("Avanza con cautela.", avanzataCauta),
            new Answer("Carica attraverso la barricata.", caricaAllaBarricata)
        );
        Dialog animeDeiCaduti = new Dialog(narrator, "Raccogli le anime dei non morti. In cima alle scale trovi un falò.");
        animeDeiCaduti.SetEvent(StoryEvent.CollectFourSouls);
        avanzataCauta.SetNext(animeDeiCaduti);
        caricaAllaBarricata.SetNext(animeDeiCaduti);

        Dialog riposoAlFalo = new Dialog(narrator, "Ti siedi al falò del Borgo. Le ferite si chiudono.");
        riposoAlFalo.SetEvent(StoryEvent.Rest);
        Dialog scelteAlFalo = new Dialog(narrator,
            "Qui puoi salire di livello. Ogni livello ti dà 15 punti vita in più e aumenta il danno di 5.");
        Dialog aumentoDiLivello = new Dialog(narrator, "Allunghi le mani verso il fuoco.");
        aumentoDiLivello.SetEvent(StoryEvent.LevelUp);
        Dialog incontroColCavaliereNero = new Dialog(narrator,
            "In un vicolo vedi un cavaliere in armatura nera. Ti dà le spalle. Puoi raggiungere la torre senza farti vedere.");
        animeDeiCaduti.SetNext(riposoAlFalo);
        riposoAlFalo.SetNext(scelteAlFalo);
        scelteAlFalo.SetEvent(StoryEvent.ShowSouls);
        scelteAlFalo.SetAnswers(
            new Answer("Prova a salire di un livello.", aumentoDiLivello),
            new Answer("Riprendi la strada.", incontroColCavaliereNero)
        );
        aumentoDiLivello.SetNext(scelteAlFalo);

        // Cavaliere Nero e Demone Toro
        Dialog duelloColCavaliereNero = new Dialog(narrator, "Il Cavaliere Nero si gira e alza la spada. Aspetti il primo colpo.");
        duelloColCavaliereNero.SetEvent(StoryEvent.BlackKnight);
        Dialog torreDelDemoneToro = new Dialog(narrator,
            "In cima alla torre il Demone Toro salta davanti a te. Una scala alle tue spalle porta sul tetto.");
        incontroColCavaliereNero.SetAnswers(
            new Answer("Ignoralo e raggiungi la torre.", torreDelDemoneToro),
            new Answer(
                "Affrontalo. Servono 5 parate e contrattacchi. Ogni parata riesce al 70%. Ogni errore costa 50 punti vita.",
                duelloColCavaliereNero)
        );
        duelloColCavaliereNero.SetNext(torreDelDemoneToro);
        Dialog attaccoDallAlto = new Dialog(narrator,
            "Sali sul tetto e salti addosso al demone. Lo ferisci prima che possa usare la sua ascia.");
        attaccoDallAlto.SetEvent(StoryEvent.AttackFromAbove);
        Dialog attaccoFrontale = new Dialog(narrator, "Resti davanti al demone e alzi la spada. Lui prepara la sua ascia.");
        attaccoFrontale.SetEvent(StoryEvent.AttackFromFront);
        torreDelDemoneToro.SetAnswers(
            new Answer("Sali e attacca dall'alto.", attaccoDallAlto),
            new Answer("Affrontalo sui bastioni.", attaccoFrontale)
        );

        // Ponte della viverna
        Dialog ponteDellaViverna = new Dialog(narrator,
            "Il Demone Toro cade dalle mura. Sul ponte successivo una viverna sputa fuoco dal castello. Ti salvi scendendo per le scale di lato.");
        ponteDellaViverna.SetEvent(StoryEvent.CollectFourSouls);
        attaccoDallAlto.SetNext(ponteDellaViverna);
        attaccoFrontale.SetNext(ponteDellaViverna);
        Dialog scalaDellaScorciatoia = new Dialog(narrator,
            "Dai un calcio alla scala. Ora arriva fino al falò del Borgo. Puoi scendere a riposare prima di tornare sul ponte.");
        Dialog ritornoAlFalo = new Dialog(narrator, "Scendi dalla scala e ti siedi di nuovo al falò.");
        ritornoAlFalo.SetEvent(StoryEvent.Rest);
        ponteDellaViverna.SetAnswers(
            new Answer("Abbassa la scala della scorciatoia.", scalaDellaScorciatoia)
        );
        Dialog incontroConLaViverna = new Dialog(narrator,
            "La viverna ti guarda dall’alto del castello. Sotto il ponte vedi un passaggio. Vicino al muro c’è uno spadone.");
        scalaDellaScorciatoia.SetAnswers(
            new Answer("Scendi a riposare.", ritornoAlFalo),
            new Answer("Risali subito sul ponte.", incontroConLaViverna)
        );
        Dialog sceltePrimaDelPonte = new Dialog(narrator, "Puoi spendere le anime che hai raccolto oppure risalire sul ponte.");
        Dialog aumentoDiLivelloPrimaDelPonte = new Dialog(narrator, "Avvicini le mani al fuoco.");
        aumentoDiLivelloPrimaDelPonte.SetEvent(StoryEvent.LevelUp);
        ritornoAlFalo.SetNext(sceltePrimaDelPonte);
        sceltePrimaDelPonte.SetEvent(StoryEvent.ShowSouls);
        sceltePrimaDelPonte.SetAnswers(
            new Answer("Prova a salire di un livello.", aumentoDiLivelloPrimaDelPonte),
            new Answer("Risali dalla scala.", incontroConLaViverna)
        );
        aumentoDiLivelloPrimaDelPonte.SetNext(sceltePrimaDelPonte);
        Dialog passaggioSottoIlPonte = new Dialog(narrator,
            "Passi sotto il ponte. Senti il fuoco sopra la testa, ma la pietra ti protegge. Esci dall’altra parte tutto intero. FINE.");
        Dialog morteTraLeFiamme = new Dialog(narrator,
            "Corri verso la viverna. Schivi la prima fiammata. La seconda copre tutto il ponte. Non hai dove andare.");
        morteTraLeFiamme.SetEvent(StoryEvent.Death);
        Dialog atterraggioDellaViverna = new Dialog(narrator,
            "Tiri una spadata al muro. Poi un’altra. La viverna si stufa del rumore, scende dal castello e atterra sul ponte. La coda ti cade davanti ai piedi.");
        Dialog ricompensaDellaViverna = new Dialog(narrator,
            "Bravo, hai visto L’Anima Oscura di Sabaku! Raccogli la Claymore da terra e con un colpo tagli la coda alla viverna. Ottieni la Drake Sword. FINE.");
        atterraggioDellaViverna.SetNext(ricompensaDellaViverna);
        ricompensaDellaViverna.SetEvent(StoryEvent.DrakeSword);
        incontroConLaViverna.SetAnswers(
            new Answer("Passa al riparo sotto il ponte.", passaggioSottoIlPonte),
            new Answer("Corri incontro alla viverna evitando le fiamme.", morteTraLeFiamme),
            new Answer("Tira spadate al muro del ponte, fai incazzare la viverna e renditi un imbecille.", atterraggioDellaViverna)
        );
        prologo.SetNext(arenaDelRifugio);
        return prologo;
    }
}
