import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ReportaccessrightsComponent } from './reportaccessrights.component';

describe('FlmaxrateComponent', () => {
  let component: ReportaccessrightsComponent;
  let fixture: ComponentFixture<ReportaccessrightsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ReportaccessrightsComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(ReportaccessrightsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
