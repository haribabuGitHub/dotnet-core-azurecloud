import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { AmailSectionComponent } from './amail-section.component';

describe('AmailSectionComponent', () => {
  let component: AmailSectionComponent;
  let fixture: ComponentFixture<AmailSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ AmailSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(AmailSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
