const { toNullableDateTime, toNullableNumber } = window.ParkingApi;

const required = true;

const entities = {
    zone: {
        title: "Zone",
        listPath: "Zone",
        detailPath: (id) => `Zone/${id}`,
        createPath: "Zone",
        updatePath: (id) => `Zone/${id}`,
        deletePath: (id) => `Zone/${id}`,
        idField: "zonaId",
        fields: [
            { name: "naziv", label: "Naziv", required },
            { name: "tipZone", label: "Tip zone", required },
            { name: "geografskoPodrocje", label: "Geografsko podrucje" },
            { name: "osnovnaTarifa", label: "Osnovna tarifa", type: "number", step: "0.01", convert: toNullableNumber },
            { name: "maxVremeMin", label: "Max vreme (min)", type: "number", convert: toNullableNumber },
            { name: "pravilaNaplate", label: "Pravila naplate", textarea: true }
        ]
    },
    parkingMesta: {
        title: "Parking mesta",
        listPath: "ParkingMesta",
        detailPath: (id) => `ParkingMesta/${id}`,
        createPath: "ParkingMesta",
        updatePath: (id) => `ParkingMesta/${id}`,
        deletePath: (id) => `ParkingMesta/${id}`,
        idField: "mestoId",
        fields: [
            { name: "zonaId", label: "Zona ID", type: "number", required, convert: Number },
            { name: "oznaka", label: "Oznaka", required },
            { name: "geografskaLok", label: "Geografska lokacija" },
            { name: "status", label: "Status", required },
            { name: "tipMesta", label: "Tip mesta", required }
        ],
        extraActions: [
            {
                label: "Mesta zone",
                needsValue: "Zona ID",
                path: (value) => `ParkingMesta/zona/${value}`
            }
        ],
        payload: (values) => values
    },
    karakteristikeMesta: {
        title: "Karakteristike mesta",
        listPath: "KarakteristikeMesta",
        detailPath: (id) => `KarakteristikeMesta/${id}`,
        createPath: (id) => `KarakteristikeMesta/${id}`,
        createMethod: "PUT",
        updatePath: (id) => `KarakteristikeMesta/${id}`,
        deletePath: (id) => `KarakteristikeMesta/${id}`,
        idField: "mestoId",
        saveLabel: "Sacuvaj karakteristike",
        fields: [
            { name: "mestoId", label: "Mesto ID", type: "number", required, convert: Number, lockOnEdit: true },
            { name: "maxDuzinaVozila", label: "Max duzina vozila", type: "number", step: "0.01", convert: toNullableNumber },
            { name: "natkrivenost", label: "Natkrivenost" },
            { name: "kameraSenzorId", label: "Kamera senzor ID" },
            { name: "nivoPristupacnosti", label: "Nivo pristupacnosti" },
            { name: "snagaKw", label: "Snaga kW", type: "number", step: "0.01", convert: toNullableNumber },
            { name: "tipKonektora", label: "Tip konektora" },
            { name: "brojPrikljucaka", label: "Broj prikljucaka", type: "number", convert: toNullableNumber },
            { name: "rezimiPunjenja", label: "Rezimi punjenja", textarea: true }
        ],
        resolveId: (values, editingId) => editingId || values.mestoId,
        payload: (values) => values
    },
    korisnici: {
        title: "Korisnici",
        listPath: "Korisnici",
        detailPath: (id, row) => `Korisnici/${id}/${(row?.tipKorisnika || "FIZICKO").toLowerCase() === "pravno" ? "pravno" : "fizicko"}`,
        createPath: (_id, values) => `Korisnici/${values.tipKorisnika === "PRAVNO" ? "pravno" : "fizicko"}`,
        updatePath: (id, values) => `Korisnici/${id}/${values.tipKorisnika === "PRAVNO" ? "pravno" : "fizicko"}`,
        deletePath: (id) => `Korisnici/${id}`,
        idField: "korisnikId",
        fields: [
            { name: "tipKorisnika", label: "Tip korisnika", required, defaultValue: "FIZICKO" },
            { name: "email", label: "Email", type: "email", required },
            { name: "telefon1", label: "Telefon 1", required },
            { name: "telefon2", label: "Telefon 2" },
            { name: "statusNaloga", label: "Status naloga", required, defaultValue: "AKTIVAN" },
            { name: "ime", label: "Ime" },
            { name: "prezime", label: "Prezime" },
            { name: "jmbg", label: "JMBG" },
            { name: "naziv", label: "Naziv firme" },
            { name: "pib", label: "PIB" },
            { name: "maticniBroj", label: "Maticni broj" },
            { name: "kontaktOsoba", label: "Kontakt osoba" },
            { name: "sediste", label: "Sediste" },
            { name: "adresa", label: "Adresa" }
        ]
    },
    vozila: {
        title: "Vozila",
        listPath: "Vozila",
        detailPath: (id) => `Vozila/${id}`,
        createPath: "Vozila",
        updatePath: (id) => `Vozila/${id}`,
        deletePath: (id) => `Vozila/${id}`,
        idField: "voziloId",
        fields: [
            { name: "korisnikId", label: "Korisnik ID", type: "number", required, convert: Number },
            { name: "registarskaOznaka", label: "Registarska oznaka", required },
            { name: "drzavaRegist", label: "Drzava registracije", defaultValue: "SRB" },
            { name: "marka", label: "Marka", required },
            { name: "model", label: "Model", required },
            { name: "tipVozila", label: "Tip vozila", required },
            { name: "duzinaM", label: "Duzina (m)", type: "number", step: "0.01", convert: toNullableNumber },
            { name: "sirinaM", label: "Sirina (m)", type: "number", step: "0.01", convert: toNullableNumber },
            { name: "pogon", label: "Pogon" }
        ],
        extraActions: [
            { label: "Vozila korisnika", needsValue: "Korisnik ID", path: (value) => `Vozila/korisnik/${value}` }
        ],
        payload: (values) => ({ ...values, korisnik: { korisnikId: values.korisnikId } })
    },
    parkiranja: {
        title: "Parkiranja",
        listPath: "Parkiranja",
        detailPath: (id) => `Parkiranja/${id}`,
        createPath: "Parkiranja",
        updatePath: (id) => `Parkiranja/${id}`,
        deletePath: (id) => `Parkiranja/${id}`,
        idField: "parkiranjeId",
        fields: [
            { name: "voziloId", label: "Vozilo ID", type: "number", required, convert: Number },
            { name: "mestoId", label: "Mesto ID", type: "number", required, convert: Number },
            { name: "zonaId", label: "Zona ID", type: "number", required, convert: Number },
            { name: "vremePocetka", label: "Vreme pocetka", type: "datetime-local", required, convert: toNullableDateTime },
            { name: "vremeZavrsetka", label: "Vreme zavrsetka", type: "datetime-local", convert: toNullableDateTime },
            { name: "obracunatiIznos", label: "Obracunati iznos", type: "number", step: "0.01", convert: toNullableNumber },
            { name: "kartaId", label: "Karta ID", type: "number", convert: toNullableNumber }
        ],
        extraActions: [
            { label: "Aktivna parkiranja", path: () => "Parkiranja/aktivna" },
            { label: "Zavrsi parkiranje", patchPrompt: "Unesi obracunati iznos", path: (id) => `Parkiranja/${id}/zavrsi`, body: Number }
        ],
        payload: (values) => ({
            vozilo: { voziloId: values.voziloId },
            mesto: { mestoId: values.mestoId },
            zona: { zonaId: values.zonaId },
            vremePocetka: values.vremePocetka,
            vremeZavrsetka: values.vremeZavrsetka,
            obracunatiIznos: values.obracunatiIznos,
            karta: values.kartaId ? { kartaId: values.kartaId } : null
        })
    },
    pretplatneKarte: {
        title: "Pretplatne karte",
        listPath: "PretplatneKarte",
        detailPath: (id) => `PretplatneKarte/${id}`,
        createPath: "PretplatneKarte",
        updatePath: (id) => `PretplatneKarte/${id}`,
        deletePath: (id) => `PretplatneKarte/${id}`,
        idField: "kartaId",
        fields: [
            { name: "korisnikId", label: "Korisnik ID", type: "number", required, convert: Number },
            { name: "tipPretplate", label: "Tip pretplate", required },
            { name: "datumPocetka", label: "Datum pocetka", type: "date", required },
            { name: "datumKraja", label: "Datum kraja", type: "date", required },
            { name: "cena", label: "Cena", type: "number", step: "0.01", required, convert: Number },
            { name: "maxVozila", label: "Max vozila", type: "number", required, convert: Number },
            { name: "status", label: "Status", defaultValue: "AKTIVNA" },
            { name: "zoneIds", label: "Zone ID-jevi (npr. 1,2,3)", required }
        ],
        extraActions: [
            { label: "Karte korisnika", needsValue: "Korisnik ID", path: (value) => `PretplatneKarte/korisnik/${value}` }
        ],
        payload: (values) => ({
            ...values,
            korisnik: { korisnikId: values.korisnikId },
            zone: values.zoneIds.split(",").map((id) => ({ zonaId: Number(id.trim()) })).filter((z) => z.zonaId)
        })
    },
    senzori: {
        title: "Senzori",
        listPath: "Senzori",
        detailPath: (id) => `Senzori/${id}`,
        createPath: "Senzori",
        updatePath: (id) => `Senzori/${id}`,
        deletePath: (id) => `Senzori/${id}`,
        idField: "senzorId",
        fields: [
            { name: "mestoId", label: "Mesto ID", type: "number", required, convert: Number },
            { name: "proizvodjac", label: "Proizvodjac", required },
            { name: "model", label: "Model", required },
            { name: "serijskiBroj", label: "Serijski broj", required },
            { name: "datumInstalacije", label: "Datum instalacije", type: "date", required },
            { name: "status", label: "Status", required },
            { name: "tipSenzora", label: "Tip senzora", required }
        ],
        extraActions: [
            { label: "Senzori mesta", needsValue: "Mesto ID", path: (value) => `Senzori/mesto/${value}` }
        ]
    },
    tarifniIntervali: {
        title: "Tarifni intervali",
        listPath: "Tarife/intervali",
        detailPath: (id) => `Tarife/intervali/${id}`,
        createPath: "Tarife/intervali",
        updatePath: (id) => `Tarife/intervali/${id}`,
        deletePath: (id) => `Tarife/intervali/${id}`,
        idField: "intervalId",
        fields: [
            { name: "zonaId", label: "Zona ID", type: "number", required, convert: Number },
            { name: "tipDana", label: "Tip dana", required },
            { name: "nazivIntervala", label: "Naziv intervala", required },
            { name: "vremeOd", label: "Vreme od", required },
            { name: "vremeDo", label: "Vreme do", required },
            { name: "cenaPosatu", label: "Cena po satu", type: "number", step: "0.01", required, convert: Number }
        ],
        extraActions: [
            { label: "Intervali zone", needsValue: "Zona ID", path: (value) => `Tarife/intervali/zona/${value}` }
        ]
    },
    dinamickeTarife: {
        title: "Dinamicke tarife",
        listPath: "Tarife/dinamicke",
        detailPath: (id) => `Tarife/dinamicke/${id}`,
        createPath: "Tarife/dinamicke",
        updatePath: (id) => `Tarife/dinamicke/${id}`,
        deletePath: (id) => `Tarife/dinamicke/${id}`,
        idField: "tarifaId",
        fields: [
            { name: "zonaId", label: "Zona ID", type: "number", required, convert: Number },
            { name: "vaziOd", label: "Vazi od", type: "datetime-local", required, convert: toNullableDateTime },
            { name: "vaziDo", label: "Vazi do", type: "datetime-local", convert: toNullableDateTime },
            { name: "cenaPosatu", label: "Cena po satu", type: "number", step: "0.01", required, convert: Number },
            { name: "faktorPopunjenosti", label: "Faktor popunjenosti", type: "number", step: "0.01", required, convert: Number },
            { name: "trajanjeMin", label: "Trajanje min", type: "number", convert: toNullableNumber },
            { name: "posebanDogadjaj", label: "Poseban dogadjaj" }
        ]
    },
    promeneTarifa: {
        title: "Promene dinamickih tarifa",
        listPath: "Tarife/dinamicke/promene",
        idField: "promenaId",
        readOnly: true,
        fields: []
    }
};

function normalizeDetailForForm(entity, detail) {
    const copy = { ...detail };
    if (copy.korisnik?.korisnikId) copy.korisnikId = copy.korisnik.korisnikId;
    if (copy.vozilo?.voziloId) copy.voziloId = copy.vozilo.voziloId;
    if (copy.mesto?.mestoId) copy.mestoId = copy.mesto.mestoId;
    if (copy.zona?.zonaId) copy.zonaId = copy.zona.zonaId;
    if (copy.karta?.kartaId) copy.kartaId = copy.karta.kartaId;
    if (Array.isArray(copy.zone)) copy.zoneIds = copy.zone.map((z) => z.zonaId).join(",");

    for (const field of entity.fields) {
        if ((field.type === "datetime-local" || field.type === "date") && copy[field.name]) {
            copy[field.name] = toInputDate(copy[field.name], field.type);
        }
    }

    return copy;
}

window.ParkingEntities = {
    entities,
    normalizeDetailForForm
};

function toInputDate(value, type) {
    const date = new Date(value);
    if (Number.isNaN(date.getTime())) {
        return value;
    }
    const pad = (part) => String(part).padStart(2, "0");
    const ymd = `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`;
    if (type === "date") {
        return ymd;
    }
    return `${ymd}T${pad(date.getHours())}:${pad(date.getMinutes())}`;
}
