# 1. Record architecture decisions

Date: 2025-01-01

## Status

Accepted

## Context

Material architectural decisions need to be discoverable and reviewable by future contributors. Verbal context fades, code comments rot, and chat history is unsearchable in practice.

## Decision

We will use **Architecture Decision Records (ADRs)** stored under `docs/adr/`, numbered sequentially, in [MADR](https://adr.github.io/madr/) format. New ADRs are added in the same PR as the change they describe.

## Consequences

- Every non-trivial change in stack, layering, or framework choice must be recorded.
- Reviewers can challenge or accept the rationale alongside the code.
- Future contributors have a paper trail.
