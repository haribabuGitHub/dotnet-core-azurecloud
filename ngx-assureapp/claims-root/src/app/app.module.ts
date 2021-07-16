import { AppRoutingModule } from './app-routing.module';
import { MatIconModule } from '@angular/material/icon';
import { MatDialogModule } from '@angular/material/dialog';
import { AppInitializer } from './app-initializer.service';
import { BrowserModule } from '@angular/platform-browser';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { NgModule, APP_INITIALIZER } from '@angular/core';
import { AppComponent } from './app.component';
import { CookieService } from 'ngx-cookie-service';
import { DxcCommonModule, DxcLocalStorageModule, DxcConfirmationDialogModule, ThemeModule, ThemeService} from '@dxc-technology/halstack-angular';
import { HttpClientModule } from '@angular/common/http';
import { NgxMaterialTimepickerModule } from 'ngx-material-timepicker';

export function startupServiceFactory(startupService: AppInitializer) {
  return (): Promise<any> => {
    return startupService.loadConfig();
  };
}

@NgModule({
  declarations: [
    AppComponent
  ],
  imports: [
    BrowserModule,
    BrowserAnimationsModule,
    HttpClientModule,
    DxcCommonModule,
    DxcConfirmationDialogModule,
    AppRoutingModule,
    MatDialogModule,
    NgxMaterialTimepickerModule,
    DxcLocalStorageModule.forRoot({
      prefix: 'rma.csc.com',
      delimiter: '.'
    }),
    ThemeModule
  ],
  providers: [AppInitializer,
    {
      provide: APP_INITIALIZER,
      useFactory: startupServiceFactory,
      deps: [AppInitializer],
      multi: true

    },
    CookieService,
    {
      provide: 'ThemeService', useClass:
        ThemeService
    }
  ],
  bootstrap: [AppComponent]
})
export class AppModule {
}
