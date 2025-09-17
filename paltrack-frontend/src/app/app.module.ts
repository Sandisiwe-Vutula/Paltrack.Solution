import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule } from '@angular/common/http';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { LoginComponent } from './components/login/login.component';
import { GridComponent } from './components/grid/grid.component';

import { AuthService } from './services/auth.service';
import { GridService } from './services/grid.service';

import { AuthGuard } from './guards/auth.guard';

// DevExtreme imports
import { 
  DxDataGridModule, 
  DxButtonModule, 
  DxTextBoxModule, 
  DxValidatorModule, 
  DxValidationSummaryModule,
  DxTemplateModule
} from 'devextreme-angular';

@NgModule({
  declarations: [
    AppComponent,
    LoginComponent,
    GridComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    HttpClientModule,
    ReactiveFormsModule,
    FormsModule,
    BrowserAnimationsModule,
    DxDataGridModule,
    DxButtonModule,
    DxTextBoxModule,
    DxValidatorModule,
    DxValidationSummaryModule,
    DxTemplateModule
  ],
  providers: [
    AuthService,
    GridService,
    AuthGuard
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }

