import { ReactiveFormsModule } from '@angular/forms';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { CookieService } from 'ngx-cookie-service';
import { AppInitializer } from './app-initializer.service';
import { HttpClientModule } from '@angular/common/http';
import { AppRoutingModule } from './app-routing.module';
import { BrowserModule } from '@angular/platform-browser';
import { APP_INITIALIZER, NgModule } from '@angular/core';
import { AppComponent } from './app.component';
import { ToastrModule } from 'ngx-toastr';
import { NgxMaterialTimepickerModule } from 'ngx-material-timepicker';
import { DxcCommonModule, DxcSpinnerModule, DxcSizeDetectorModule, DxcResizeService, DxcDateModule, DxcConfirmationDialogModule, DxcLocalStorageModule, ThemeModule, ThemeService } from '@dxc-technology/halstack-angular';
import { MatDialogModule } from '@angular/material/dialog';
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
    ReactiveFormsModule,
    MatDialogModule,
    DxcCommonModule,
    DxcSpinnerModule,
    DxcDateModule,
    DxcConfirmationDialogModule,
    DxcSizeDetectorModule,
    HttpClientModule,
    NgxMaterialTimepickerModule,
    DxcLocalStorageModule
    .forRoot({
      prefix: 'rma.csc.com',
      delimiter: '.'
    }),
    ToastrModule.forRoot(),
    AppRoutingModule,
    ThemeModule
  ],
  providers: [AppInitializer,
    {
      provide: APP_INITIALIZER,
      useFactory: startupServiceFactory,
      deps: [AppInitializer],
      multi: true

    },
    {
      provide: 'ThemeService', useClass:
        ThemeService
    },
    CookieService, DxcResizeService],
  bootstrap: [AppComponent]
})
export class AppModule { }
