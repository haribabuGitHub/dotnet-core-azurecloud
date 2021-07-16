import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { LocalMessageSectionComponent } from './local-message-section.component';

describe('LocalMessageSectionComponent', () => {
  let component: LocalMessageSectionComponent;
  let fixture: ComponentFixture<LocalMessageSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ LocalMessageSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(LocalMessageSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
