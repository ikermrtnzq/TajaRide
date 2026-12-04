export class Evento {
    constructor(
        public idEvento: string,
        public nombreEvento: string,
        public capacidadEvento: string,
        public localizacionEvento: string,
        public fechaEvento: Date,
        public organizadorEvento: string,
        public costeEvento: string,
        public grupoEvento: boolean
    ) {}
}