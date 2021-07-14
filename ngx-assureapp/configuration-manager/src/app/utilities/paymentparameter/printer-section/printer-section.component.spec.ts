import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { PrinterSectionComponent } from './printer-section.component';

describe('PrinterSectionComponent', () => {
  let component: PrinterSectionComponent;
  let fixture: ComponentFixture<PrinterSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ PrinterSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(PrinterSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
