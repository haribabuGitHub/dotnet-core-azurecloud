import { CookieService } from 'ngx-cookie-service';
import { GridDemoComponent } from './grid-demo/grid-demo.component';
import { ResizeService } from './../../../assureclaims-common/src/lib/components/size-detector.service';
import { SizeDetectorComponent } from './../../../assureclaims-common/src/lib/components/size-detector/size-detector.component';
import { GridModule } from './../../../assureclaims-common/src/lib/components/grid/grid.module';
import { LookupModule } from './../../../assureclaims-common/src/lib/components/lookup/lookup.module';
import { BrowserModule } from '@angular/platform-browser';
import { NgModule } from '@angular/core';
import { ThemeService } from 'dxc-ngx-cdk';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { LabelModule } from './../../../assureclaims-common/src/lib/components/label/label.module';
import { MatTabsModule, MatInputModule, MatIconModule, MatRadioButton, MatRadioModule, MatProgressSpinnerModule, MatButtonModule, MatCardModule, MatCheckboxModule, MatSelectModule } from '@angular/material';
import { AssureclaimsCommonModule } from './../../../assureclaims-common/src/lib/assureclaims-common.module';
import { LocalStorageModule } from 'angular-2-local-storage';
@NgModule({
   declarations: [
      AppComponent,
      SizeDetectorComponent,
      GridDemoComponent
   ],
   imports: [
      BrowserModule,
      AppRoutingModule,
      MatInputModule,
      MatCheckboxModule,
      MatButtonModule,
      MatTabsModule,
      MatIconModule,
      MatSelectModule,
      MatRadioModule,
      MatProgressSpinnerModule,
      MatCardModule,
      AssureclaimsCommonModule.forRoot(),
      LabelModule,
      LookupModule,
      GridModule,
      LocalStorageModule.forRoot({
        prefix: 'rma.csc.com',
        storageType: 'localStorage'
      })
   ],
   providers: [ResizeService, CookieService],
   bootstrap: [
      AppComponent
   ]
})
export class AppModule { }
