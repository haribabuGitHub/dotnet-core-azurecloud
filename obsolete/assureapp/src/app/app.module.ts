import { AppRoutingModule } from './app-routing.module';
import { MatDialogModule, MatIconModule, MatSlideToggleModule } from '@angular/material';
import { AppInitializer } from './app-initializer.service';
// import { CoreModule } from './core/core.module';
import { BrowserModule } from '@angular/platform-browser';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { NgModule, APP_INITIALIZER } from '@angular/core';
import { AppComponent } from './app.component';
import { LocalStorageModule } from 'angular-2-local-storage';
import { APP_BASE_HREF, Location } from '@angular/common';
import { CookieService } from 'ngx-cookie-service';

import { AssureclaimsCommonModule, InterceptorService, HttpcallService, MessageToast, ConfirmationDialogModule }
  from 'dxc-claims-lib';
import { HTTP_INTERCEPTORS, HttpClientModule } from '@angular/common/http';
import { ToastrModule } from 'ngx-toastr';
import { NgxMaterialTimepickerModule } from 'ngx-material-timepicker';
import {ThemesModule} from '../app/core/themes/themes.module';

export function startupServiceFactory(startupService: AppInitializer) {
  return (): Promise<any> => {
    return startupService.loadConfig();
  };
}

@NgModule({
  // entryComponents:[ MessageToast],
  declarations: [
    AppComponent
  ],
  imports: [
    ThemesModule,
    BrowserModule,
    BrowserAnimationsModule,
    HttpClientModule,
    AssureclaimsCommonModule,
    ConfirmationDialogModule,
    AppRoutingModule,
    MatDialogModule,
    // CoreModule.forRoot(),
    NgxMaterialTimepickerModule,
    LocalStorageModule.forRoot({
      prefix: 'rma.csc.com',
      storageType: 'localStorage'
    })
    // ToastrModule.forRoot({toastComponent: MessageToast}),
  ],
  providers: [AppInitializer,
    {
      provide: APP_INITIALIZER,
      useFactory: startupServiceFactory,
      deps: [AppInitializer],
      multi: true

    },
    CookieService
    // { provide: APP_BASE_HREF, useValue: '/riskmasterux/assureclaims/'}
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
