import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { AuthService } from '../../services/auth.service';

@Component({
    selector: 'app-perfil',
    standalone: false,
    templateUrl: './perfil.html',
    styleUrl: './perfil.css'
})
export class Perfil implements OnInit {

    public perfil: any = null;
    constructor(
      private _service: AuthService,
      private _cdr : ChangeDetectorRef
    ) {}

    async ngOnInit(): Promise<void> {
        //console.log('ENTRANDO EN PERFIL');

        try {
            let respuesta = await this._service.obtenerPerfilAsync();
            this.perfil = respuesta.usuario;
            this._cdr.detectChanges();
            //console.log('PERFIL GUARDADO:', this.perfil);
        }
        catch (error) {
            console.log('ERROR PERFIL:', error);
            this.perfil = null;
        }
    }
}