import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { PrintCheckSectionComponent } from './print-check-section.component';

describe('PrintCheckSectionComponent', () => {
  let component: PrintCheckSectionComponent;
  let fixture: ComponentFixture<PrintCheckSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ PrintCheckSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(PrintCheckSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
