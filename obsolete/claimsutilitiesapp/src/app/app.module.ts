import { ReactiveFormsModule } from '@angular/forms';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { CookieService } from 'ngx-cookie-service';
import { AppInitializer } from './app-initializer.service';
import { HttpClientModule } from '@angular/common/http';
import { AppRoutingModule } from './app-routing.module';
import { BrowserModule } from '@angular/platform-browser';
import { APP_INITIALIZER, NgModule } from '@angular/core';
import { AppComponent } from './app.component';
import { LocalStorageModule } from 'angular-2-local-storage';
import { ToastrModule } from 'ngx-toastr';
import { NgxMaterialTimepickerModule } from 'ngx-material-timepicker';
import {ThemesModule} from '../app/themes/themes.module';
import {
  AssureclaimsCommonModule, SizeDetectorModule,
  ResizeService, ConfirmationDialogModule,
  AssurespinnerModule, DatepickerModule
} from 'dxc-claims-lib';
import { MatDialogModule } from '@angular/material';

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
    ThemesModule,
    BrowserModule,
    BrowserAnimationsModule,
    ReactiveFormsModule,
    MatDialogModule,
    AssureclaimsCommonModule.forRoot(),
    AssurespinnerModule,
    DatepickerModule,
    ConfirmationDialogModule,
    SizeDetectorModule,
    HttpClientModule,
    NgxMaterialTimepickerModule,
    LocalStorageModule.forRoot({
      prefix: 'rma.csc.com',
      storageType: 'localStorage'
    }),
    ToastrModule.forRoot(),
    AppRoutingModule
  ],
  providers: [AppInitializer,
    {
      provide: APP_INITIALIZER,
      useFactory: startupServiceFactory,
      deps: [AppInitializer],
      multi: true

    },
    CookieService, ResizeService],
  bootstrap: [AppComponent]
})
export class AppModule { }
