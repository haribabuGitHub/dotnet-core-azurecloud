import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { OdgSectionComponent } from './odg-section.component';

describe('OdgSectionComponent', () => {
  let component: OdgSectionComponent;
  let fixture: ComponentFixture<OdgSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ OdgSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(OdgSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
