import { ComponentFixture, TestBed } from '@angular/core/testing';
import { OshaAvailableReportComponent } from './oshaavailablereport.component';

describe('OshaAvailableReportComponent', () => {
  let component: OshaAvailableReportComponent;
  let fixture: ComponentFixture<OshaAvailableReportComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ OshaAvailableReportComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(OshaAvailableReportComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
