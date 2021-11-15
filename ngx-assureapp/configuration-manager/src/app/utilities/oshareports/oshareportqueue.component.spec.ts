import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OshaReportComponent } from './oshareportqueue.component';

describe('OshaReportComponent', () => {
  let component: OshaReportComponent;
  let fixture: ComponentFixture<OshaReportComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ OshaReportComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(OshaReportComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
