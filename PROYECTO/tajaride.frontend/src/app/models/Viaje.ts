export interface Viaje {
  estadoReserva?: string;
  idViaje: number;
  idCoche: number;
  idConductor: number;
  nombreConductor: string;
  imagenConductor: string | null;
  inicio: string;
  destino: string;
  fechaViaje: string | null;
  horaSalida: string | null;
  tipoViaje: string;
  observacionesViaje: string | null;
  capacidad: number;
  pasajerosConfirmados: number;
  plazasDisponibles: number;
}

export interface Coche {
  idCoche: number;
  idUsuario: number;
  capacidad: string;
}

export interface Pasajero {
  idPasajero: number;
  idUsuario: number;
  idViaje: number;
  nombre: string;
  imagen: string | null;
}

export interface Coordenadas {
  latitud: number;
  longitud: number;
}

export interface Punto extends Coordenadas {
  puntoEncuentro: string | null;
  horaRecogida: string | null;
  observacionesRecogida: string | null;
}

export interface Solicitud {
  faltaRecogida?: boolean;
  venceUtc?: string | null;
  punto: (Punto & { propuestoPor: 'PASAJERO' | 'CONDUCTOR' }) | null;
  idSolicitud: number;
  idUsuario: number;
  idViaje: number;
  nombre: string;
  imagen: string | null;
  estadoSolicitud: string;
  tipoSolicitud: string;
  mensajeSolicitud: string | null;
}

export interface PersonaListaEspera {
  idListaEspera: number;
  idUsuario: number;
  idViaje: number;
  nombre: string;
  imagen: string | null;
  fechaAlta: string;
  estado: string;
}

export interface NuevoViaje {
  idCoche: number;
  inicio: string;
  destino: string;
  fechaViaje: string;
  horaSalida: string;
  tipoViaje: string;
  observacionesViaje: string;
}
