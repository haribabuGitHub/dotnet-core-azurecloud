import { LookupModule } from './../../../assureclaims-common/src/lib/components/lookup/lookup.module';
import { BrowserModule } from '@angular/platform-browser';
import { NgModule } from '@angular/core';
import { ThemeService } from 'dxc-ngx-cdk';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { LabelModule } from './../../../assureclaims-common/src/lib/components/label/label.module';
import { AssureclaimsCommonModule } from './../../../assureclaims-common/src/lib/assureclaims-common.module';
@NgModule({
  declarations: [
    AppComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    AssureclaimsCommonModule.forRoot(),
    LabelModule,
    LookupModule
  ],
  providers: [{ provide: 'ThemeService', useClass: ThemeService }],
  bootstrap: [AppComponent]
})
export class AppModule { }
