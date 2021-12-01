import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { NccicodeandstaterelationshipComponent } from './nccicodeandstaterelationship.component';

describe('NccicodeandstaterelationshipComponent', () => {
  let component: NccicodeandstaterelationshipComponent;
  let fixture: ComponentFixture<NccicodeandstaterelationshipComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ NccicodeandstaterelationshipComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(NccicodeandstaterelationshipComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
